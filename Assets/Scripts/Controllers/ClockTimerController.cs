using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ClockTimerController : MonoBehaviour
{
    public event Action<DateTime> OnTimeUpdate;

    [Header("Server")]
    [SerializeField] private string _timeApiUrl = "https://yandex.com/time/sync.json";

    private DateTime _currentTime;
    public DateTime CurrentTime => _currentTime;

    private TimeSpan _deltaTime = TimeSpan.Zero;
    private Coroutine _timerCoroutine;
    private bool _isSavingDelta;
    private bool _isResettingDelta;

    private const string DELTA_SECONDS_KEY = "ClockDeltaSeconds";

    private async void Start()
    {
        LoadDeltaFromPlayerPrefs();
        await SyncWithServer();
        StartTimer();
    }

    private void StartTimer()
    {
        if (_timerCoroutine != null) StopCoroutine(_timerCoroutine);
        _timerCoroutine = StartCoroutine(TimerUpdate());
    }

    private IEnumerator TimerUpdate()
    {
        while (true)
        {
            _currentTime = _currentTime.AddSeconds(1);
            OnTimeUpdate?.Invoke(_currentTime);
            yield return new WaitForSeconds(1f);
        }
    }

    public void StopTimer()
    {
        if (_timerCoroutine != null)
        {
            StopCoroutine(_timerCoroutine);
            _timerCoroutine = null;
        }
    }

    public void PlayTimer()
    {
        if (_timerCoroutine != null) return;
        _timerCoroutine = StartCoroutine(TimerUpdate());
    }

    public void UpdateCurrentTime(DateTime newTime)
    {
        _currentTime = newTime;
        OnTimeUpdate?.Invoke(_currentTime);
    }

    public async UniTask<bool> SyncWithServer()
    {
        DateTime? serverTime = await TimeWebRequest.GetServerTime(_timeApiUrl);
        if (serverTime.HasValue)
        {
            _currentTime = serverTime.Value.Add(_deltaTime);
            Debug.Log($"Синхронизация: сервер={serverTime.Value:HH:mm:ss}, текущее={_currentTime:HH:mm:ss}, дельта={_deltaTime.TotalSeconds:F2} сек");
            OnTimeUpdate?.Invoke(_currentTime);
            return true;
        }
        Debug.LogError("Не удалось синхронизироваться с сервером. Использую предыдущее время.");
        return false;
    }

    public async void SaveDeltaWithTime()
    {
        if (_isSavingDelta || _isResettingDelta) return;
        _isSavingDelta = true;

        DateTime timeBeforeRequest = _currentTime;
        DateTime? serverTime = await TimeWebRequest.GetServerTime(_timeApiUrl);

        if (serverTime.HasValue)
        {
            _deltaTime = timeBeforeRequest - serverTime.Value;
            PlayerPrefs.SetFloat(DELTA_SECONDS_KEY, (float)_deltaTime.TotalSeconds);
            PlayerPrefs.Save();
            Debug.Log($"Дельта сохранена: {_deltaTime.TotalSeconds:F2} сек (сервер={serverTime.Value:HH:mm:ss})");
        }
        _isSavingDelta = false;
    }

    public async UniTask ResetDeltaAsync()
    {
        if (_isResettingDelta || _isSavingDelta) return;
        _isResettingDelta = true;

        StopTimer();

        _deltaTime = TimeSpan.Zero;
        PlayerPrefs.DeleteKey(DELTA_SECONDS_KEY);
        PlayerPrefs.Save();

        DateTime? serverTime = await TimeWebRequest.GetServerTime(_timeApiUrl);
        if (serverTime.HasValue)
        {
            _currentTime = serverTime.Value;
            Debug.Log($"Дельта сброшена. Текущее время: {_currentTime:HH:mm:ss}");
        }
        else
        {
            Debug.LogWarning("Не удалось получить серверное время при сбросе дельты.");
        }

        OnTimeUpdate?.Invoke(_currentTime);
        StartTimer();
        _isResettingDelta = false;
    }

    private void LoadDeltaFromPlayerPrefs()
    {
        if (PlayerPrefs.HasKey(DELTA_SECONDS_KEY))
        {
            float deltaSeconds = PlayerPrefs.GetFloat(DELTA_SECONDS_KEY);
            _deltaTime = TimeSpan.FromSeconds(deltaSeconds);
            Debug.Log($"Загружена дельта: {_deltaTime.TotalSeconds:F2} сек");
        }
        else
        {
            _deltaTime = TimeSpan.Zero;
            Debug.Log("Дельта не найдена, используется 0");
        }
    }

    private void OnDestroy()
    {
        if (_timerCoroutine != null) StopCoroutine(_timerCoroutine);
    }
}