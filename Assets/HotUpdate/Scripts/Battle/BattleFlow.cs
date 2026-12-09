using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;
public static class BattleFlow
{
        public const float ResultDelay = 2f;
        public static async UniTask ShowResultAsync(bool win, string bossName)
    {
        await UniTask.WaitForSeconds(ResultDelay);
        UIManager.Instance.HidePanel<GamePanel>();
        var panel = await UIManager.Instance.ShowPanel<ResultPanel>();
        panel.ShowResult(win, bossName);
    }
        public static async UniTask ReturnToMainMenuAsync()
    {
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
