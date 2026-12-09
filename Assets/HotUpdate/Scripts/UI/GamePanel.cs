using UnityEngine;
using UnityEngine.UI;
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
