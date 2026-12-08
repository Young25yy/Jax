using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;

/// <summary>
/// 战斗结算流程：胜负表现 → 结算面板 → 返回主菜单。
/// 原先这套流程在 Jax.PlayerWin / Volibear.EnemyWin / ResultPanel.backBtn 里各写了一遍，
/// 现在统一收在这里，角色类只负责喊一句"我赢了/我输了"。
/// </summary>
public static class BattleFlow
{
    /// <summary>胜利/嘲讽动作播完再弹结算的等待时间（秒）</summary>
    public const float ResultDelay = 2f;

    /// <summary>
    /// 显示结算面板：先让胜负动作播完，再冻结战斗并弹出提示。
    /// </summary>
    public static async UniTask ShowResultAsync(bool win, string bossName)
    {
        await UniTask.WaitForSeconds(ResultDelay);

        UIManager.Instance.HidePanel<GamePanel>();
        var panel = await UIManager.Instance.ShowPanel<ResultPanel>();
        panel.ShowResult(win, bossName);
    }

    /// <summary>
    /// 从结算面板返回主菜单：恢复时间倍率、收起 UI、切回 Start 场景并换回菜单音乐。
    /// </summary>
    public static async UniTask ReturnToMainMenuAsync()
    {
        // 结算时 Time.timeScale 被冻结成 0，先恢复再播音效
        Time.timeScale = 1f;
        await AudioManager.Instance.PlaySound("Click1");

        UIManager.Instance.HidePanel<ResultPanel>();
        UIManager.Instance.HidePanel<GamePanel>();

        var package = YooAssets.GetPackage("DefaultPackage");
        var handle = package.LoadSceneAsync("Scenes_Start");
        handle.Completed += async (h) =>
        {
            h.Release();
            await UIManager.Instance.SetCanvas();
            await UIManager.Instance.ShowPanel<StartPanel>();
            await AudioManager.Instance.PlayMusic("BackMusic_Start");
            Cursor.lockState = CursorLockMode.None;
        };
    }
}
