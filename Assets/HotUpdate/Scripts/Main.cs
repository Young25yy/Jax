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
            // async void 里的异常会被吞掉，这里兜底输出，便于定位启动期问题
            Debug.LogError($"[Main] 启动流程异常：{e}");
        }
    }
}
