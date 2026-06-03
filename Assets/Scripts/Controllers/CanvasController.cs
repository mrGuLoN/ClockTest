using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class CanvasController : MonoBehaviour
{
    public event Action<bool> OnSetCanChange;

    [SerializeField] private Toggle _canChangeToggle;
    [SerializeField] private Button _canChangeButton;
    [SerializeField] private Button _deleteDeltaButton;

    private bool _canChange = false;
    private bool _isDeletingDelta = false;

    [Inject] private ClockTimerController _clockTimerController;

    private void Start()
    {
        _canChangeToggle.isOn = _canChange;
        OnSetCanChange?.Invoke(_canChange);

        _canChangeButton.onClick.AddListener(ToggleCanChange);
        _deleteDeltaButton.onClick.AddListener(OnDeleteDeltaClicked);
    }

    private void ToggleCanChange()
    {
        _canChange = !_canChange;
        _canChangeToggle.isOn = _canChange;
        OnSetCanChange?.Invoke(_canChange);
    }

    private async void OnDeleteDeltaClicked()
    {
        if (_isDeletingDelta) return;
        _isDeletingDelta = true;
        _deleteDeltaButton.interactable = false;

        await _clockTimerController.ResetDeltaAsync();

        _deleteDeltaButton.interactable = true;
        _isDeletingDelta = false;
    }

    private void OnDestroy()
    {
        _canChangeButton.onClick.RemoveListener(ToggleCanChange);
        _deleteDeltaButton.onClick.RemoveListener(OnDeleteDeltaClicked);
    }
}