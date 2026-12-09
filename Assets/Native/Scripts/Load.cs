using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using YooAsset;
using HybridCLR;
using System.Linq;
public class Load : MonoBehaviour
{
        public EPlayMode playMode = EPlayMode.HostPlayMode;
        public string packageName = "DefaultPackage";
        public string defaultHostServer = string.Empty;
        public string fallbackHostServer = string.Empty;
        public int downloadMaxConcurrency = 4;
        public int downloadRetryCount = 3;
        public int manifestTimeout = 60;
        public List<string> aotMetaAssemblies = new List<string>();
        public string hotUpdateAssemblyName = "HotUpdate";
        public string hotUpdateEntryType = "HotUpdateEntry";
        public string hotUpdateEntryMethod = "Entry";
        public HotUpdatePanel updatePanel;
        public HotUpdateTipPanel updateTipPanel;
        private const string DllLocationPrefix = "DLLs_";
    private const string StateCheck = "校验中";
    private const string StateDownload = "下载中";
    private const string StateLoad = "加载中";
    private static bool _yooInitialized = false;
    private ResourcePackage _package;
    private bool _running = false;
    private bool _userSure = false;
    private bool _userQuit = false;
    private ResourceDownloaderOperation _downloader;
    private void Start()
    {
        StartCoroutine(HotUpdateFlow());
    }
        private IEnumerator HotUpdateFlow()
    {
        if (_running)
            yield break;
        _running = true;
        if (updateTipPanel != null)
            updateTipPanel.Hide();
        if (updatePanel != null)
        {
            updatePanel.Show();
            updatePanel.SetProgress(0f);
            updatePanel.SetState(StateCheck);
        }
        try
        {
            if (!_yooInitialized)
            {
                YooAssets.Initialize();
                _yooInitialized = true;
            }
        }
        catch (Exception e)
        {
            SetUIState($"初始化失败：{e.Message}");
            Debug.LogError($"[Load] YooAssets.Initialize failed : {e}");
            _running = false;
            yield break;
        }
        yield return StartCoroutine(InitializePackage());
        if (_running == false)
            yield break;
        var versionOperation = _package.RequestPackageVersionAsync();
        yield return versionOperation;
        if (versionOperation.Status != EOperationStatus.Succeeded)
        {
            SetUIState($"校验失败：{versionOperation.Error}");
            Debug.LogError($"[Load] Request package version failed : {versionOperation.Error}");
            _running = false;
            yield break;
        }
        Debug.Log($"[Load] Package version : {versionOperation.PackageVersion}");
        var loadOptions = new LoadPackageManifestOptions(versionOperation.PackageVersion, manifestTimeout);
        var manifestOperation = _package.LoadPackageManifestAsync(loadOptions);
        yield return manifestOperation;
        if (manifestOperation.Status != EOperationStatus.Succeeded)
        {
            SetUIState($"校验失败：{manifestOperation.Error}");
            Debug.LogError($"[Load] Load package manifest failed : {manifestOperation.Error}");
            _running = false;
            yield break;
        }
        var downloaderOptions = new ResourceDownloaderOptions(downloadMaxConcurrency, downloadRetryCount);
        _downloader = _package.CreateResourceDownloader(downloaderOptions);
        if (_downloader.TotalDownloadCount == 0)
        {
            Debug.Log("[Load] No update files were found.");
            yield return StartCoroutine(EnterLoadStateAndRunHotUpdate());
        }
        else
        {
            long totalBytes = _downloader.TotalDownloadBytes;
            float sizeMB = Mathf.Clamp(totalBytes / 1048576f, 0.1f, float.MaxValue);
            Debug.Log($"[Load] Found update files. Count: {_downloader.TotalDownloadCount}, Size: {sizeMB:0.0}MB.");
            _userSure = false;
            _userQuit = false;
            if (updateTipPanel != null)
            {
                updateTipPanel.ShowMessage($"存在新版本，下载需{sizeMB:0.0}MB。是否立即下载？", OnSureButton, OnQuitButton);
            }
            else
            {
                Debug.LogError("[Load] updateTipPanel is missing! Force start download.");
                _userSure = true;
            }
            while (_userSure == false && _userQuit == false)
                yield return null;
            if (_userQuit)
            {
                QuitGame();
                yield break;
            }
            if (updateTipPanel != null)
                updateTipPanel.Hide();
            if (updatePanel != null)
            {
                updatePanel.SetState(StateDownload);
                updatePanel.SetProgress(0f);
            }
            _downloader.DownloadProgressChanged += OnDownloadProgressChanged;
            _downloader.StartDownload();
            yield return _downloader;
            if (_downloader.Status != EOperationStatus.Succeeded)
            {
                SetUIState($"下载失败：{_downloader.Error}");
                Debug.LogError($"[Load] Download files failed : {_downloader.Error}");
                _running = false;
                yield break;
            }
            Debug.Log("[Load] Download files completed.");
            yield return StartCoroutine(EnterLoadStateAndRunHotUpdate());
        }
    }
        private IEnumerator EnterLoadStateAndRunHotUpdate()
    {
        SetUIProgress(1f);
        SetUIState(StateLoad);
        var metaNames = new List<string>();
        if (aotMetaAssemblies != null)
        {
            foreach (var name in aotMetaAssemblies)
            {
                if (string.IsNullOrEmpty(name) == false)
                    metaNames.Add(NormalizeAssemblyName(name));
            }
        }
        foreach (var metaName in metaNames)
        {
            byte[] dllBytes = null;
            yield return StartCoroutine(LoadDllBytes(BuildDllLocation(metaName), bytes => dllBytes = bytes));
            if (dllBytes == null)
            {
                Debug.LogWarning($"[Load] Skip AOT meta assembly '{metaName}' because its raw file is missing.");
                continue;
            }
            var loadImageError = RuntimeApi.LoadMetadataForAOTAssembly(dllBytes, HomologousImageMode.SuperSet);
            if (loadImageError != LoadImageErrorCode.OK)
            {
                Debug.LogError($"[Load] Load AOT metadata '{metaName}' failed, error code : {loadImageError}");
            }
            else
            {
                Debug.Log($"[Load] Load AOT metadata '{metaName}' success.");
            }
        }
        byte[] hotUpdateDllBytes = null;
        yield return StartCoroutine(LoadDllBytes(BuildDllLocation(hotUpdateAssemblyName), bytes => hotUpdateDllBytes = bytes));
        if (hotUpdateDllBytes == null)
        {
            SetUIState($"加载失败：未找到热更程序集 {hotUpdateAssemblyName}");
            Debug.LogError($"[Load] Hot update assembly '{hotUpdateAssemblyName}' is missing.");
            _running = false;
            yield break;
        }
        Assembly hotUpdateAssembly;
        Type entryType;
        MethodInfo entryMethod;
        try
        {
            hotUpdateAssembly = Assembly.Load(hotUpdateDllBytes);
            Debug.Log($"[Load] Load hot update assembly '{hotUpdateAssemblyName}' success.");
            entryType = hotUpdateAssembly.GetType(hotUpdateEntryType);
            if (entryType == null)
                throw new Exception($"Entry type '{hotUpdateEntryType}' was not found in assembly.");
            entryMethod = entryType.GetMethod(hotUpdateEntryMethod, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (entryMethod == null)
                throw new Exception($"Entry method '{hotUpdateEntryType}.{hotUpdateEntryMethod}' was not found.");
        }
        catch (Exception e)
        {
            SetUIState($"加载失败：{e.Message}");
            Debug.LogError($"[Load] Prepare hot update entry failed : {e}");
            _running = false;
            yield break;
        }
        Debug.Log("[Load] Wait 1.5 seconds before invoking hot update entry.");
        yield return new WaitForSeconds(1.5f);
        try
        {
            entryMethod.Invoke(null, null);
            Debug.Log($"[Load] Invoke '{hotUpdateEntryType}.{hotUpdateEntryMethod}' success.");
        }
        catch (Exception e)
        {
            SetUIState($"进入游戏失败:{e.InnerException?.Message ?? e.Message}");
            Debug.LogError($"[Load] Invoke hot update entry failed : {e}");
        }
        finally
        {
            _running = false;
        }
    }
        private IEnumerator InitializePackage()
    {
        if (!YooAssets.TryGetPackage(packageName, out _package))
            _package = YooAssets.CreatePackage(packageName);
        InitializePackageOperation initializeOperation = null;
        if (playMode == EPlayMode.EditorSimulateMode)
        {
            var buildResult = EditorSimulateBuildInvoker.Build(packageName, (int)EBundleType.VirtualAssetBundle);
            string packageRoot = buildResult.PackageRootDirectory;
            var createParameters = new EditorSimulateModeOptions();
            createParameters.EditorFileSystemParameters = FileSystemParameters.CreateDefaultEditorFileSystemParameters(packageRoot);
            createParameters.EditorFileSystemParameters.AddParameter(EFileSystemParameter.VirtualWebglMode, true);
            createParameters.EditorFileSystemParameters.AddParameter(EFileSystemParameter.VirtualDownloadMode, true);
            createParameters.EditorFileSystemParameters.AddParameter(EFileSystemParameter.VirtualDownloadSpeed, 1024 * 1000 * 10);
            createParameters.EditorFileSystemParameters.AddParameter(EFileSystemParameter.AsyncSimulateMinFrame, 5);
            createParameters.EditorFileSystemParameters.AddParameter(EFileSystemParameter.AsyncSimulateMaxFrame, 10);
            initializeOperation = _package.InitializePackageAsync(createParameters);
        }
        if (playMode == EPlayMode.OfflinePlayMode)
        {
            var createParameters = new OfflinePlayModeOptions();
            createParameters.BuiltinFileSystemParameters = FileSystemParameters.CreateDefaultBuiltinFileSystemParameters();
            initializeOperation = _package.InitializePackageAsync(createParameters);
        }
        if (playMode == EPlayMode.HostPlayMode)
        {
            if (string.IsNullOrEmpty(defaultHostServer))
            {
                SetUIState("校验失败：未配置资源服务器地址");
                Debug.LogError("[Load] defaultHostServer is empty.");
                _running = false;
                yield break;
            }
            IRemoteService remoteService = new RemoteService(defaultHostServer, fallbackHostServer);
            var createParameters = new HostPlayModeOptions();
            createParameters.BuiltinFileSystemParameters = FileSystemParameters.CreateDefaultBuiltinFileSystemParameters();
            createParameters.BuiltinFileSystemParameters.AddParameter(EFileSystemParameter.CopyBuiltinPackageManifest, true);
            createParameters.CacheFileSystemParameters = FileSystemParameters.CreateDefaultSandboxFileSystemParameters(remoteService);
            initializeOperation = _package.InitializePackageAsync(createParameters);
        }
        if (playMode == EPlayMode.WebPlayMode)
        {
            var createParameters = new WebPlayModeOptions();
            createParameters.WebServerFileSystemParameters = FileSystemParameters.CreateDefaultWebServerFileSystemParameters();
            initializeOperation = _package.InitializePackageAsync(createParameters);
        }
        if (initializeOperation == null)
        {
            SetUIState($"校验失败：不支持运行模式 {playMode}");
            Debug.LogError($"[Load] Unsupported play mode : {playMode}");
            _running = false;
            yield break;
        }
        yield return initializeOperation;
        if (initializeOperation.Status != EOperationStatus.Succeeded)
        {
            SetUIState($"校验失败：{initializeOperation.Error}");
            Debug.LogError($"[Load] Initialize package failed : {initializeOperation.Error}");
            _running = false;
        }
    }
        private void SetUIProgress(float value)
    {
        if (updatePanel != null)
            updatePanel.SetProgress(value);
    }
        private void SetUIState(string state)
    {
        if (updatePanel != null)
            updatePanel.SetState(state);
    }
        private void OnDownloadProgressChanged(DownloadProgressChangedEventArgs args)
    {
        SetUIProgress(args.Progress);
    }
    private void OnSureButton()
    {
        _userSure = true;
    }
    private void OnQuitButton()
    {
        _userQuit = true;
    }
        private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
        private static string NormalizeAssemblyName(string assemblyName)
    {
        if (assemblyName.EndsWith(".dll", StringComparison.Ordinal))
            assemblyName = assemblyName.Substring(0, assemblyName.Length - 4);
        return assemblyName;
    }
        private static string BuildDllLocation(string assemblyName)
    {
        return $"{DllLocationPrefix}{NormalizeAssemblyName(assemblyName)}.dll";
    }
        private IEnumerator LoadDllBytes(string location, Action<byte[]> callback)
    {
        if (_package == null)
        {
            callback?.Invoke(null);
            yield break;
        }
        var textHandle = _package.LoadAssetAsync<TextAsset>(location);
        yield return textHandle;
        if (textHandle.Status == EOperationStatus.Succeeded && textHandle.AssetObject is TextAsset textAsset)
        {
            byte[] data = textAsset.bytes;
            textHandle.Release();
            callback?.Invoke(data);
            yield break;
        }
        textHandle.Release();
        var rawHandle = _package.LoadAssetAsync<RawFileObject>(location);
        yield return rawHandle;
        if (rawHandle.Status == EOperationStatus.Succeeded && rawHandle.AssetObject is RawFileObject rawFileObject)
        {
            byte[] data = rawFileObject.GetBytes();
            rawHandle.Release();
            callback?.Invoke(data);
            yield break;
        }
        rawHandle.Release();
        Debug.LogWarning($"[Load] Load dll bytes failed at location '{location}' : {textHandle.Error}");
        callback?.Invoke(null);
    }
        private class RemoteService : IRemoteService
    {
        private readonly List<string> _remoteUrls = new List<string>();
        public RemoteService(string defaultHostServer, string fallbackHostServer)
        {
            if (string.IsNullOrEmpty(defaultHostServer) == false)
                _remoteUrls.Add(defaultHostServer);
            if (string.IsNullOrEmpty(fallbackHostServer) == false)
                _remoteUrls.Add(fallbackHostServer);
        }
        public IReadOnlyList<string> GetRemoteUrls(string fileName)
        {
            List<string> result = new List<string>(_remoteUrls.Count);
            foreach (var url in _remoteUrls)
                result.Add($"{url}/{fileName}");
            return result;
        }
    }
}
