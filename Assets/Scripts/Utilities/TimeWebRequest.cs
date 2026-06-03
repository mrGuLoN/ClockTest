using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public static class TimeWebRequest
{
    [Serializable]
    private class YandexTimeResponse
    {
        public long time;
    }

    public static async UniTask<DateTime?> GetServerTime(string apiUrl, int timeoutSeconds = 5)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(apiUrl))
        {
            request.timeout = timeoutSeconds;
            try
            {
                await request.SendWebRequest().ToUniTask();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonUtility.FromJson<YandexTimeResponse>(request.downloadHandler.text);
                    if (response != null && response.time != 0)
                    {
                        return DateTimeOffset.FromUnixTimeMilliseconds(response.time).LocalDateTime;
                    }
                }
                else
                {
                    Debug.LogError($"Ошибка запроса времени: {request.error}");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Исключение при запросе времени: {e.Message}");
            }
            return null;
        }
    }
}