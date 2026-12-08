using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;

/// <summary>
/// 战斗结算面板：胜利 / 失败提示。
/// 复用 TipPanel 的视觉风格（半透明遮罩 + 边框图 + 45 号白字 + 棕色按钮），
/// 战斗中冻结时间，由玩家选择「返回主菜单」或「再来一次」。
/// </summary>
public class ResultPanel : BasePanel
{
    public TMP_Text titleText;
    public TMP_Text infoText;
    public Button backBtn;
    public Button retryBtn;

    private int levelId;

    void Start()
    {
        backBtn.onClick.AddListener(async () =>
        {
            // 时间已被冻结，音效需要能放完，先恢复时间倍率再播放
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

        retryBtn.onClick.AddListener(async () =>
        {
            Time.timeScale = 1f;
            await AudioManager.Instance.PlaySound("Click1");
            UIManager.Instance.HidePanel<ResultPanel>();
            await UIManager.Instance.ShowPanel<GamePanel>();

            var package = YooAssets.GetPackage("DefaultPackage");
            var handle = package.LoadSceneAsync("Scenes_Level" + levelId);
            handle.Completed += async (handle) =>
            {
                handle.Release();
                await UIManager.Instance.SetCanvas();
                await AudioManager.Instance.PlaySound("Level" + levelId + "_In");
                await AudioManager.Instance.PlayMusic("BackMusic_Battle");
            };
        });
    }

    /// <summary>
    /// 显示结算结果。
    /// </summary>
    /// <param name="win">true=胜利，false=失败</param>
    /// <param name="levelName">Boss / 关卡名，用于拼接提示文案</param>
    /// <param name="levelId">重试时用来加载对应关卡场景</param>
    public void ShowResult(bool win, string levelName, int levelId)
    {
        this.levelId = levelId;

        titleText.text = win ? "胜利" : "失败";
        infoText.text = win ? $"已击败 {levelName}" : $"被 {levelName} 击败了";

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
