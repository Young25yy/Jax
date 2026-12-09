using UnityEngine;
public class Main : MonoBehaviour
{
    async void Start()
    {
        try
        {
            await GameDataManager.Instance.Init();
            await UIManager.Instance.SetCanvas();
            AudioManager.Instance.SetAudioRoot();
            await AudioManager.Instance.PlayMusic("BackMusic_Start");
            await UIManager.Instance.ShowPanel<LoginPanel>();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Main] 启动流程异常：{e}");
        }
    }
}
