using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using YooAsset;

public class AudioManager
{
    private static AudioManager instance = new AudioManager();
    public static AudioManager Instance => instance;
    public Dictionary<string, AudioClip> clipDic = new Dictionary<string, AudioClip>();
    public AudioSource musicAudioSource;
    public AudioSource soundAudioSource;
    public GameObject audioRoot;

    // 保留已加载资源的句柄：一旦 Release，clipDic 里的 AudioClip 会变成“Unity 空对象”，
    // 之后 PlayOneShot 就会拿到 null 而静音。
    private readonly Dictionary<string, AssetHandle> clipHandles = new Dictionary<string, AssetHandle>();
    // 同一音效并发请求时复用同一个加载任务，避免重复加载。
    private readonly Dictionary<string, UniTask<AudioClip>> loadingTasks = new Dictionary<string, UniTask<AudioClip>>();

    public void SetAudioRoot()
    {
        if (audioRoot == null)
        {
            audioRoot = new GameObject("AudioRoot");
            musicAudioSource = audioRoot.AddComponent<AudioSource>();
            soundAudioSource = audioRoot.AddComponent<AudioSource>();
            musicAudioSource.playOnAwake = false;
            musicAudioSource.loop = true;
            soundAudioSource.playOnAwake = false;
            GameObject.DontDestroyOnLoad(audioRoot);
        }
    }
    public void SetMusicAudioSource()
    {
        musicAudioSource.volume = GameDataManager.Instance.settingData.musicVolume;
        musicAudioSource.mute = !GameDataManager.Instance.settingData.isMusicOn;
    }

    /// <summary>
    /// 加载并缓存音频资源（缓存命中直接返回，加载中的同名请求会复用同一个任务）。
    /// </summary>
    private UniTask<AudioClip> LoadClipAsync(string clipName)
    {
        if (clipDic.TryGetValue(clipName, out var cached) && cached != null)
            return UniTask.FromResult(cached);

        if (loadingTasks.TryGetValue(clipName, out var loading) && loading.Status == UniTaskStatus.Pending)
            return loading;

        var task = LoadClipInternalAsync(clipName);
        loadingTasks[clipName] = task;
        return AwaitAndCleanup(clipName, task);
    }

    private async UniTask<AudioClip> AwaitAndCleanup(string clipName, UniTask<AudioClip> task)
    {
        try
        {
            return await task;
        }
        finally
        {
            loadingTasks.Remove(clipName);
        }
    }

    private async UniTask<AudioClip> LoadClipInternalAsync(string clipName)
    {
        var package = YooAssets.GetPackage("DefaultPackage");
        var handle = package.LoadAssetAsync<AudioClip>("Audio_" + clipName);
        await handle;

        var clip = handle.AssetObject as AudioClip;
        if (clip == null)
        {
            Debug.LogError($"[Audio] 加载音频失败：'{clipName}'，status={handle.Status}，error={handle.Error}");
            handle.Release();
            return null;
        }

        if (clipHandles.TryGetValue(clipName, out var oldHandle) && oldHandle != null)
            oldHandle.Release();

        clipHandles[clipName] = handle;
        clipDic[clipName] = clip;
        return clip;
    }

    async public UniTask PlayMusic(string clipName)
    {
        var clip = await LoadClipAsync(clipName);
        if (clip == null) return;

        musicAudioSource.clip = clip;
        musicAudioSource.volume = GameDataManager.Instance.settingData.musicVolume;
        musicAudioSource.mute = !GameDataManager.Instance.settingData.isMusicOn;
        musicAudioSource.time = 0f;
        musicAudioSource.Play();
    }
    public UniTask PlayMusic(AudioClip clip)
    {
        if (clip == null) return UniTask.CompletedTask;

        musicAudioSource.clip = clip;
        musicAudioSource.volume = GameDataManager.Instance.settingData.musicVolume;
        musicAudioSource.mute = !GameDataManager.Instance.settingData.isMusicOn;
        musicAudioSource.time = 0f;
        musicAudioSource.Play();
        return UniTask.CompletedTask;
    }
    async public UniTask PlaySound(string clipName)
    {
        var clip = await LoadClipAsync(clipName);
        if (clip == null) return;

        soundAudioSource.volume = GameDataManager.Instance.settingData.soundVolume;
        soundAudioSource.mute = !GameDataManager.Instance.settingData.isSoundOn;
        soundAudioSource.PlayOneShot(clip);
    }
    public UniTask PlaySound(AudioClip clip)
    {
        if (clip == null) return UniTask.CompletedTask;

        soundAudioSource.volume = GameDataManager.Instance.settingData.soundVolume;
        soundAudioSource.mute = !GameDataManager.Instance.settingData.isSoundOn;
        soundAudioSource.PlayOneShot(clip);
        return UniTask.CompletedTask;
    }
    async public UniTask PlaySoundAt(string clipName, GameObject obj)
    {
        var clip = await LoadClipAsync(clipName);
        if (clip == null) return;

        AudioSource audioSource = obj.GetComponent<AudioSource>();
        if (audioSource == null) audioSource = obj.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = GameDataManager.Instance.settingData.soundVolume;
        audioSource.mute = !GameDataManager.Instance.settingData.isSoundOn;
        audioSource.spatialBlend = 1;
        audioSource.PlayOneShot(clip);
    }
    public UniTask PlaySoundAt(AudioClip clip, GameObject obj)
    {
        if (clip == null) return UniTask.CompletedTask;

        AudioSource audioSource = obj.GetComponent<AudioSource>();
        if (audioSource == null) audioSource = obj.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = GameDataManager.Instance.settingData.soundVolume;
        audioSource.mute = !GameDataManager.Instance.settingData.isSoundOn;
        audioSource.spatialBlend = 1;
        audioSource.PlayOneShot(clip);
        return UniTask.CompletedTask;
    }
}
