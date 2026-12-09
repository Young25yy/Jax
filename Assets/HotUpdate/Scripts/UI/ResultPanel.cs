using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class ResultPanel : BasePanel
{
    public TMP_Text titleText;
    public TMP_Text infoText;
    public Button backBtn;
    void Start()
    {
        backBtn.onClick.AddListener(async () => await BattleFlow.ReturnToMainMenuAsync());
    }
        public void ShowResult(bool win, string bossName)
    {
        titleText.text = win ? "胜利" : "失败";
        infoText.text = win ? $"已击败 {bossName}" : $"被 {bossName} 击败了";
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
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
