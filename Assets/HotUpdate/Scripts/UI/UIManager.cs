using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using YooAsset;

/// <summary>
/// 面板管理器：统一负责 UI 预制体的加载、实例化、层级排序与生命周期。
/// 面板自身只关心自己的控件与按钮。
/// </summary>
public class UIManager
{
    private static UIManager instance = new UIManager();
    public static UIManager Instance => instance;

    public Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();
    public Canvas canvas;
    public Camera UICamera;

    /// <summary>
    /// 创建（或复用）常驻 Canvas，并把 UI 相机叠加到主相机栈上。
    /// </summary>
    public async UniTask SetCanvas()
    {
        if (canvas == null)
        {
            var package = YooAssets.GetPackage("DefaultPackage");
            var assetHandle = package.LoadAssetAsync<GameObject>("Prefabs_Canvas");
            await assetHandle;

            if (assetHandle.AssetObject == null)
            {
                Debug.LogError("[UIManager] 加载 Prefabs_Canvas 失败，UI 无法显示");
                return;
            }

            var insHandle = assetHandle.InstantiateAsync();
            await insHandle;
            canvas = insHandle.Result.GetComponent<Canvas>();
            UICamera = canvas.worldCamera;
            GameObject.DontDestroyOnLoad(canvas.gameObject);
        }

        if (Camera.main == null)
        {
            Debug.LogError("[UIManager] 当前场景没有 MainCamera，跳过 UI 相机叠栈");
            return;
        }

        var cameraData = Camera.main.GetUniversalAdditionalCameraData();
        if (UICamera != null && cameraData.cameraStack.Contains(UICamera) == false)
            cameraData.cameraStack.Add(UICamera);
    }

    /// <summary>
    /// 显示面板：已创建过就复用，否则按 "Panels_面板名" 从资源包加载预制体。
    /// </summary>
    public async UniTask<T> ShowPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;

        if (panelDic.TryGetValue(panelName, out var cached) && cached is T cachedPanel)
        {
            cachedPanel.gameObject.SetActive(true);
            cachedPanel.transform.SetParent(canvas.transform);
            cachedPanel.transform.SetAsLastSibling();
            cachedPanel.Show();
            return cachedPanel;
        }

        if (canvas == null)
        {
            Debug.LogError($"[UIManager] Canvas 尚未创建，无法显示 {panelName}");
            return null;
        }

        string address = "Panels_" + panelName;
        var package = YooAssets.GetPackage("DefaultPackage");
        var assetHandle = package.LoadAssetAsync<GameObject>(address);
        await assetHandle;

        if (assetHandle.AssetObject == null)
        {
            Debug.LogError($"[UIManager] 加载面板失败：{address}（检查 Prefabs/Panels 下是否有同名预制体并已打进资源包）");
            return null;
        }

        var insHandle = assetHandle.InstantiateAsync(new InstantiateOptions(true, canvas.transform, false));
        await insHandle;

        var panel = insHandle.Result.GetComponent<T>();
        assetHandle.Release();

        if (panel == null)
        {
            Debug.LogError($"[UIManager] 面板根节点缺少组件 {typeof(T).Name}：{address}");
            return null;
        }

        panel.gameObject.SetActive(true);
        panelDic[panelName] = panel;
        panel.transform.SetAsLastSibling();
        panel.Show();
        return panel;
    }

    public void HidePanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.TryGetValue(panelName, out var panel) == false || panel == null) return;

        panel.Hide();
        panel.gameObject.SetActive(false);
    }
}
