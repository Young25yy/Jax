using UnityEngine;
using UnityEngine.UI;
public class SettingPanel : BasePanel
{
    public Button backBtn;
    public Toggle musicTog;
    public Toggle soundTog;
    public Slider musicSlider;
    public Slider soundSlider;
    public void Start()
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
