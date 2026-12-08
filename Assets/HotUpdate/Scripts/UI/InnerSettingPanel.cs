using UnityEngine;
using UnityEngine.UI;
using YooAsset;

public class InnerSettingPanel : BasePanel
{
    public Button continueBtn;
    public Button quitBtn;
    public Toggle musicTog;
    public Toggle soundTog;
    public Slider musicSlider;
    public Slider soundSlider;

    async public void Start()
    {
        SyncFromData();
        continueBtn.onClick.AddListener(async () =>
        {
            await AudioManager.Instance.PlaySound("Click1");
            GameDataManager.Instance.SaveSettingData();
            UIManager.Instance.HidePanel<InnerSettingPanel>();
        });
        quitBtn.onClick.AddListener(async () =>
        {
            await AudioManager.Instance.PlaySound("Click1");
            GameDataManager.Instance.SaveSettingData();
            UIManager.Instance.HidePanel<InnerSettingPanel>();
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
        // 面板复用时按当前数据刷新（不回写、不触发 Click 音效）
        if (GameDataManager.Instance.settingData != null)
            SyncFromData();
        Time.timeScale = 0.1f;
        Cursor.lockState = CursorLockMode.None;
    }
    public override void Hide()
    {
        base.Hide();
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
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
