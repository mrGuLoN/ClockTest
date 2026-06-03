using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using Zenject;

public class ElectronicClockView : AbstractClockView
{
    [Header("Digital Display")]
    [SerializeField] private TMP_InputField _timeInput;

    private bool _isEditing;

    private void Start()
    {
        if (_timeInput != null)
        {
            _timeInput.contentType = TMP_InputField.ContentType.Standard;
            _timeInput.characterLimit = 6;
            _timeInput.onValidateInput += ValidateTimeInput;
            _timeInput.onSelect.AddListener(_ => StartEdit());
            _timeInput.onEndEdit.AddListener(_ => EndEdit());
        }
    }

    private char ValidateTimeInput(string text, int charIndex, char addedChar)
    {
        if (!char.IsDigit(addedChar)) return '\0';
        if (text.Length >= 6) return '\0';
        return addedChar;
    }

    private void StartEdit()
    {
        if (_isEditing||!_isCanChange) return;

        _isEditing = true;
        _clockTimerController.StopTimer();
        Debug.Log("StartEdit");
        DateTime current = _clockTimerController.CurrentTime;
        _timeInput.text = current.ToString("HHmmss");
        _timeInput.stringPosition = 6;
    }

    private void EndEdit()
    {
        if (!_isEditing) return;
        _isEditing = false;

        string digits = Regex.Replace(_timeInput.text, @"[^\d]", "");
        if (digits.Length < 6) digits = digits.PadRight(6, '0');

        int hours = int.Parse(digits.Substring(0, 2));
        int minutes = int.Parse(digits.Substring(2, 2));
        int seconds = int.Parse(digits.Substring(4, 2));

        hours = Mathf.Clamp(hours, 0, 23);
        minutes = Mathf.Clamp(minutes, 0, 59);
        seconds = Mathf.Clamp(seconds, 0, 59);

        DateTime current = _clockTimerController.CurrentTime;
        DateTime newTime = new DateTime(current.Year, current.Month, current.Day, hours, minutes, seconds);

        _clockTimerController.UpdateCurrentTime(newTime);
        _clockTimerController.SaveDeltaWithTime();
        _clockTimerController.PlayTimer();

        _timeInput.text = _clockTimerController.CurrentTime.ToString("HH:mm:ss");
        
        //Чтоб если мы завершаем ввод времени ентером, то автоматом сбрасывался фокус с инпутфилд
        if (UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }

    protected override void UpdateTimer(DateTime timeData)
    {
        if (_isEditing) return;
        if (_timeInput != null && !_timeInput.isFocused)
            _timeInput.text = timeData.ToString("HH:mm:ss");
    }

    protected override void SetCanChange(bool canChange)
    {
        base.SetCanChange(canChange);
        if (_timeInput != null)
            _timeInput.interactable = canChange;

        if (!canChange && _isEditing)
            EndEdit();
    }

    private void OnDestroy()
    {
        if (_timeInput != null)
        {
            _timeInput.onValidateInput -= ValidateTimeInput;
            _timeInput.onSelect.RemoveListener(_ => StartEdit());
            _timeInput.onEndEdit.RemoveListener(_ => EndEdit());
        }
    }
}