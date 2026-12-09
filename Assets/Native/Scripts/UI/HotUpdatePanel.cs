using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class HotUpdatePanel : MonoBehaviour
{
    public Slider progressSlider;
    public TMP_Text progressText;
    public TMP_Text stateText;
        public void Show()
    {
        gameObject.SetActive(true);
    }
        public void Hide()
    {
        gameObject.SetActive(false);
    }
        public void SetProgress(float value)
    {
        value = Mathf.Clamp01(value);
        if (progressSlider != null)
            progressSlider.value = value;
        if (progressText != null)
            progressText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }
        public void SetState(string state)
    {
        if (stateText != null)
            stateText.text = state;
    }
}
