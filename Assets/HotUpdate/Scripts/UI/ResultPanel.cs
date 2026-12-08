using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;

/// <summary>
/// 战斗结算面板：胜利 / 失败提示。
/// 复用 TipPanel 的视觉风格（半透明遮罩 + 边框图 + 45 号白字 + 棕色按钮），
/// 战斗中冻结时间，只提供一个「返回主菜单」按钮。
/// </summary>
public class ResultPanel : BasePanel
{
    public TMP_Text titleText;
    public TMP_Text infoText;
    public Button backBtn;

    void Start()
    {
        backBtn.onClick.AddListener(async () =>
        {
            // 时间已被冻结，先恢复时间倍率再播放音效
            Time.timeScale = 1f;
            await AudioManager.Instance.PlaySound("Click1");
            UIManager.Instance.HidePanel<ResultPanel>();
            UIManager.Instance.HidePanel<GamePanel>();

            var package = YooAssets.GetPackage("DefaultPackage");
            var handle = package.LoadSceneAsync("Scenes_Start");
            handle.Completed += async (handle) =>
            {
                handle.Release();
                await UIManager.Instance.SetCanvas();
                await UIManager.Instance.ShowPanel<StartPanel>();
                await AudioManager.Instance.PlayMusic("BackMusic_Start");
                Cursor.lockState = CursorLockMode.None;
            };
        });
    }

    /// <summary>
    /// 显示结算结果。
    /// </summary>
    /// <param name="win">true=胜利，false=失败</param>
    /// <param name="bossName">本关 Boss 名，用于拼接提示文案</param>
    public void ShowResult(bool win, string bossName)
    {
        titleText.text = win ? "胜利" : "失败";
        infoText.text = win ? $"已击败 {bossName}" : $"被 {bossName} 击败了";

        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        // 冻结战斗，防止面板期间 Boss 继续行动
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public override void Hide()
    {
        base.Hide();
        Time.timeScale = 1f;
    }
}
