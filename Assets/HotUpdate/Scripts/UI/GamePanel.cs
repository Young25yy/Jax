using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 战斗 HUD：BOSS/玩家血条、四个技能 CD 图标、ESC 呼出设置。
/// 血量走 EventCenter 推送；技能 CD 由 HUD 每帧读取玩家状态（角色不再主动推 UI 数据）。
/// </summary>
public class GamePanel : BasePanel
{
    public Slider enemyHPSlider;
    public Slider playerHPSlider;
    public Image QImage;
    public Image EImage;
    public Image RImage;
    public Image TImage;

    private Jax player;

    void OnEnable()
    {
        EventCenter.Instance.AddListener<float>(EventType.EnemyHPChange, EnemyHPChange);
        EventCenter.Instance.AddListener<float>(EventType.PlayerHPChange, PlayerHPChange);
    }

    void OnDisable()
    {
        EventCenter.Instance.RemoveListener<float>(EventType.EnemyHPChange, EnemyHPChange);
        EventCenter.Instance.RemoveListener<float>(EventType.PlayerHPChange, PlayerHPChange);
    }

    void EnemyHPChange(float value)
    {
        enemyHPSlider.value = value;
    }

    void PlayerHPChange(float value)
    {
        playerHPSlider.value = value;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OpenSetting();
            return;
        }

        UpdateSkillCooldownUI();
    }

    async void OpenSetting()
    {
        await UIManager.Instance.ShowPanel<InnerSettingPanel>();
    }

    /// <summary>
    /// 技能 CD 由 HUD 主动读取玩家当前状态；切换关卡后旧的 Jax 被销毁，
    /// player 变成 Unity 空对象，这里会重新查找一次。
    /// </summary>
    void UpdateSkillCooldownUI()
    {
        if (player == null)
        {
            player = FindObjectOfType<Jax>();
            if (player == null) return;
        }

        QImage.fillAmount = player.QCooldownPercent;
        EImage.fillAmount = player.ECooldownPercent;
        RImage.fillAmount = player.RCooldownPercent;
        TImage.fillAmount = player.TCooldownPercent;
    }
}
