using System;
using UnityEngine;
using Zenject;

public abstract class AbstractClockView : MonoBehaviour
{
    [Inject] protected ClockTimerController _clockTimerController;
    [Inject] protected CanvasController _canvasController;
    protected bool _isCanChange;   // доступно ли редактирование

    protected virtual void Awake()
    {
        _clockTimerController.OnTimeUpdate += UpdateTimer;
        _canvasController.OnSetCanChange += SetCanChange;
    }

    protected virtual void SetCanChange(bool canChange)
    {
        _isCanChange = canChange;
    }

    protected virtual void UpdateTimer(DateTime timeData) { }

    protected virtual void OnDestroy()
    {
        _clockTimerController.OnTimeUpdate -= UpdateTimer;
        _canvasController.OnSetCanChange -= SetCanChange;
    }
}