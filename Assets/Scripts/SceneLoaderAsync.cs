using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class SceneLoaderAsync : MonoBehaviour
{
    [SerializeField] private string _sceneAddressableName;
    [SerializeField] private GameObject _mockup;

    private void Start()
    {
        DontDestroyOnLoad(this.gameObject);
        LoadSceneAsync(_sceneAddressableName);
    }

    public async void LoadSceneAsync(string sceneName)
    {
        try
        {
            Debug.Log($"Старт загрузки сцены {sceneName}");
            var handle = Addressables.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                if (_mockup) _mockup.SetActive(false);
            }
            else
            {
                Debug.LogError($"Не удалось загрузить сцену {sceneName}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
        }
    }
    
}