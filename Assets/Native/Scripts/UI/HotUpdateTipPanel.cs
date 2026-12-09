using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class HotUpdateTipPanel : MonoBehaviour
{
    public TMP_Text infoText;
    public Button sureBtn;
    public Button quitBtn;
    public AudioSource audioSource;
    private Action _onSure;
    private Action _onQuit;
        public void ShowMessage(string info, Action onSure, Action onQuit)
    {
        _onSure = onSure;
        _onQuit = onQuit;
        if (infoText != null)
            infoText.text = info;
        if (sureBtn != null)
        {
            sureBtn.onClick.RemoveAllListeners();
            sureBtn.onClick.AddListener(() =>
            {
                audioSource.Play();
            });
            sureBtn.onClick.AddListener(OnSureClicked);
        }
        if (quitBtn != null)
        {
            quitBtn.onClick.RemoveAllListeners();
            quitBtn.onClick.AddListener(() =>
            {
                audioSource.Play();
            });
            quitBtn.onClick.AddListener(OnQuitClicked);
        }
        gameObject.SetActive(true);
    }
        public void Hide()
    {
        gameObject.SetActive(false);
        _onSure = null;
        _onQuit = null;
    }
    private void OnSureClicked()
    {
        Action callback = _onSure;
        if (callback != null)
            callback.Invoke();
    }
    private void OnQuitClicked()
    {
        Action callback = _onQuit;
        if (callback != null)
            callback.Invoke();
    }
}
