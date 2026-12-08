using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Button backBtn;
    public Toggle musicTog;
    public Toggle soundTog;
    public Slider musicSlider;
    public Slider soundSlider;

    async public void Start()
    {
        SyncFromData();
        backBtn.onClick.AddListener(async () =>
        {
            await AudioManager.Instance.PlaySound("Click1");
            GameDataManager.Instance.SaveSettingData();
            UIManager.Instance.HidePanel<SettingPanel>();
        });
        musicTog.onValueChanged.AddListener(async (value) =>
        {
            await AudioManager.Instance.PlaySound("Click1");
            GameDataManager.Instance.settingData.isMusicOn = value;
            AudioManager.Instance.SetMusicAudioSource();
        });
        soundTog.onValueChanged.AddListener(async (value) =>
        {
            await AudioManager.Instance.PlaySound("Click1");
            GameDataManager.Instance.settingData.isSoundOn = value;
        });
        musicSlider.onValueChanged.AddListener((value) =>
        {
            GameDataManager.Instance.settingData.musicVolume = value;
            AudioManager.Instance.SetMusicAudioSource();
        });
        soundSlider.onValueChanged.AddListener((value) =>
        {
            GameDataManager.Instance.settingData.soundVolume = value;
        });
    }

    public override void Show()
    {
        base.Show();
        // 面板是复用的，每次打开都要按当前数据刷新（不回写、不触发 Click 音效）
        if (GameDataManager.Instance.settingData != null)
            SyncFromData();
    }

    private void SyncFromData()
    {
        var data = GameDataManager.Instance.settingData;
        musicTog.SetIsOnWithoutNotify(data.isMusicOn);
        soundTog.SetIsOnWithoutNotify(data.isSoundOn);
        musicSlider.SetValueWithoutNotify(data.musicVolume);
        soundSlider.SetValueWithoutNotify(data.soundVolume);
    }
}
