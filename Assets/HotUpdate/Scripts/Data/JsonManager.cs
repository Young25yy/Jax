using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using LitJson;
using UnityEngine;
public class JsonManager
{
    private static JsonManager instance = new JsonManager();
    public static JsonManager Instance => instance;
    private JsonManager()
    {
    }
    private const string FolderName = "Configs";
        private static string SaveDir => Path.Combine(Application.streamingAssetsPath, FolderName);
    private static string GetSavePath(string fileName) => Path.Combine(SaveDir, fileName + ".json");
    private readonly Dictionary<string, object> pendingWrites = new Dictionary<string, object>();
    private bool isWriting;
        public void SaveData(object data, string fileName)
    {
        lock (pendingWrites)
        {
            pendingWrites[fileName] = data;
        }
        if (isWriting == false)
        {
            isWriting = true;
            WriteLoopAsync().Forget();
        }
    }
    private async UniTaskVoid WriteLoopAsync()
    {
        while (true)
        {
            string fileName;
            object data;
            lock (pendingWrites)
            {
                if (pendingWrites.Count == 0)
                {
                    isWriting = false;
                    return;
                }
                using (var it = pendingWrites.GetEnumerator())
                {
                    it.MoveNext();
                    fileName = it.Current.Key;
                    data = it.Current.Value;
                }
                pendingWrites.Remove(fileName);
            }
            await WriteOnceAsync(fileName, data);
        }
    }
    private async UniTask WriteOnceAsync(string fileName, object data)
    {
        string path = GetSavePath(fileName);
        string jsonStr;
        try
        {
            jsonStr = JsonMapper.ToJson(data);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Json] 序列化失败：{fileName}\n{e}");
            return;
        }
        string dir = Path.GetDirectoryName(path);
        await UniTask.RunOnThreadPool(() =>
        {
            try
            {
                if (Directory.Exists(dir) == false)
                    Directory.CreateDirectory(dir);
                string tempPath = path + ".tmp";
                File.WriteAllText(tempPath, jsonStr);
                if (File.Exists(path))
                    File.Delete(path);
                File.Move(tempPath, path);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[Json] 写盘失败：{path}\n{e}");
            }
        });
    }
    public async UniTask<T> LoadData<T>(string fileName) where T : class
    {
        string path = GetSavePath(fileName);
        if (File.Exists(path))
        {
            string jsonStr = await File.ReadAllTextAsync(path);
            return Parse<T>(fileName, jsonStr);
        }
        return null;
    }
    private T Parse<T>(string fileName, string jsonStr) where T : class
    {
        if (string.IsNullOrWhiteSpace(jsonStr))
            return null;
        try
        {
            return JsonMapper.ToObject<T>(jsonStr);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Json] 解析失败：{fileName}\n{e}\n内容：{jsonStr}");
            return null;
        }
    }
}
