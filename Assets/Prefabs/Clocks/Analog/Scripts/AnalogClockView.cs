using System;
using UnityEngine;
using Zenject;

public class AnalogClockView : AbstractClockView
{
    [Header("Analog Clock VisualData")]
    [SerializeField] private Transform _hourArrowPointRotate;
    [SerializeField] private Transform _minuteArrowPointRotate;
    [SerializeField] private Transform _secondArrowPointRotate;

    private Camera _camera;
    private Transform _currentTransform;
    private ETypeTimerChange _currentHandType = ETypeTimerChange.None;
    private bool _isEditing;

    [Inject] private InputController _inputController;

    private enum ETypeTimerChange { None, Hour, Minute, Second }

    private void Start()
    {
        if (AreCollidersPresent())
        {
            _inputController.OnPointerDown += OnPointerDown;
            _inputController.OnPointerUp += OnPointerUp;
            _inputController.OnDrag += OnDrag;
            _camera = Camera.main;
        }
    }

    private bool AreCollidersPresent()
    {
        return (_hourArrowPointRotate != null && _hourArrowPointRotate.GetComponent<Collider2D>() != null) ||
               (_minuteArrowPointRotate != null && _minuteArrowPointRotate.GetComponent<Collider2D>() != null) ||
               (_secondArrowPointRotate != null && _secondArrowPointRotate.GetComponent<Collider2D>() != null);
    }

    protected override void UpdateTimer(DateTime timeData)
    {
        if (_currentHandType != ETypeTimerChange.None || _isEditing) return;

        int hour12 = timeData.Hour % 12;
        float hourAngle = AngleTimeHelper.HourToAngle(hour12, timeData.Minute);
        float minuteAngle = AngleTimeHelper.MinuteToAngle(timeData.Minute, timeData.Second);
        float secondAngle = AngleTimeHelper.SecondToAngle(timeData.Second);

        _hourArrowPointRotate.localEulerAngles = new Vector3(0, 0, -hourAngle);
        _minuteArrowPointRotate.localEulerAngles = new Vector3(0, 0, -minuteAngle);
        _secondArrowPointRotate.localEulerAngles = new Vector3(0, 0, -secondAngle);
    }

    private void OnPointerDown(Vector2 screenPos)
    {
        if (_camera == null || !_isCanChange) return;

        Vector2 worldPoint = _camera.ScreenToWorldPoint(screenPos);
        RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

        _currentHandType = GetHandTypeByTransform(hit.collider?.transform);

        if (_currentHandType != ETypeTimerChange.None)
        {
            _currentTransform = GetTransformByHandType(_currentHandType);
            _clockTimerController.StopTimer();
            _isEditing = true;
        }
        else
        {
            _isEditing = false;
            _currentTransform = null;
        }
    }

    private void OnDrag(Vector2 screenPos)
    {
        if (_currentHandType == ETypeTimerChange.None || _currentTransform == null || _camera == null)
            return;
        // Делаем проекцию точки вращения на экран и получаем вектор
        Vector2 objScreenPos = _camera.WorldToScreenPoint(_currentTransform.position);
        Vector2 targetDir = (screenPos - objScreenPos).normalized;
        if (targetDir == Vector2.zero) return;
        
        // Вычисляем угол поворота точки вращения так, чтобы проекция на экран вектора transform.up совпадала с вектором от проекции точки вращения до точки касания
        Vector3 worldUp = _currentTransform.up;
        Vector2 upScreenPos = _camera.WorldToScreenPoint(_currentTransform.position + worldUp);
        Vector2 currentUpDir = (upScreenPos - objScreenPos).normalized;

        float angle = Vector2.SignedAngle(currentUpDir, targetDir);
        _currentTransform.Rotate(0, 0, angle, Space.Self);

        float currentLocalAngle = -_currentTransform.localEulerAngles.z;
        ApplyTimeFromAngle(currentLocalAngle, _currentHandType);
    }

    private void OnPointerUp(Vector2 screenPos)
    {
        if (_currentHandType == ETypeTimerChange.None || _currentTransform == null)
            return;

        _currentHandType = ETypeTimerChange.None;
        _currentTransform = null;
        _isEditing = false;

        _clockTimerController.SaveDeltaWithTime();
        _clockTimerController.PlayTimer();
    }

    // В зависимости от выбранной стрелки обновляем время на всех остальных часах.
    private void ApplyTimeFromAngle(float angleDeg, ETypeTimerChange handType)
    {
        DateTime current = _clockTimerController.CurrentTime;
        DateTime newTime = current;

        switch (handType)
        {
            case ETypeTimerChange.Hour:
                int hour = AngleTimeHelper.AngleToHour(angleDeg);
                bool isPM = current.Hour >= 12;
                int finalHour = hour % 12;
                if (isPM) finalHour += 12;
                if (finalHour == 24) finalHour = 0;
                newTime = new DateTime(current.Year, current.Month, current.Day, finalHour, current.Minute, current.Second);
                break;

            case ETypeTimerChange.Minute:
                int minute = AngleTimeHelper.AngleToMinute(angleDeg);
                newTime = new DateTime(current.Year, current.Month, current.Day, current.Hour, minute, current.Second);
                break;

            case ETypeTimerChange.Second:
                int second = AngleTimeHelper.AngleToSecond(angleDeg);
                newTime = new DateTime(current.Year, current.Month, current.Day, current.Hour, current.Minute, second);
                break;
        }

        _clockTimerController.UpdateCurrentTime(newTime);
    }

    private ETypeTimerChange GetHandTypeByTransform(Transform t)
    {
        if (t == _hourArrowPointRotate) return ETypeTimerChange.Hour;
        if (t == _minuteArrowPointRotate) return ETypeTimerChange.Minute;
        if (t == _secondArrowPointRotate) return ETypeTimerChange.Second;
        return ETypeTimerChange.None;
    }

    private Transform GetTransformByHandType(ETypeTimerChange type)
    {
        return type switch
        {
            ETypeTimerChange.Hour => _hourArrowPointRotate,
            ETypeTimerChange.Minute => _minuteArrowPointRotate,
            ETypeTimerChange.Second => _secondArrowPointRotate,
            _ => null
        };
    }

    protected override void SetCanChange(bool canChange)
    {
        base.SetCanChange(canChange);
        if (!canChange && _isEditing)
        {
            OnPointerUp(Vector2.zero);
        }
    }

    private void OnDestroy()
    {
        if (_inputController != null)
        {
            _inputController.OnPointerDown -= OnPointerDown;
            _inputController.OnPointerUp -= OnPointerUp;
            _inputController.OnDrag -= OnDrag;
        }
    }
}