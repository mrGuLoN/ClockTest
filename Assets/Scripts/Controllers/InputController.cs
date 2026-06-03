using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class InputController : MonoBehaviour
{
    public event Action<Vector2> OnPointerDown;
    public event Action<Vector2> OnPointerUp;
    public event Action<Vector2> OnDrag;

    private bool _isDragging;
    private bool _inputEnabled;
    private Mouse _mouse;
    private Touchscreen _touchscreen;

    [Inject] private CanvasController _canvasController;

    private void Start()
    {
        _mouse = Mouse.current;
        _touchscreen = Touchscreen.current;
        _canvasController.OnSetCanChange += SetInputEnabled;
    }

    private void SetInputEnabled(bool enabled)
    {
        _inputEnabled = enabled;
        if (!enabled && _isDragging)
        {
            _isDragging = false;
            if (_mouse != null && _mouse.leftButton.wasReleasedThisFrame == false)
                OnPointerUp?.Invoke(GetCurrentPosition());
        }
    }

    private Vector2 GetCurrentPosition()
    {
        if (_mouse != null) return _mouse.position.ReadValue();
        if (_touchscreen != null && _touchscreen.primaryTouch.isInProgress)
            return _touchscreen.primaryTouch.position.ReadValue();
        return Vector2.zero;
    }

    private void Update()
    {
        if (!_inputEnabled) return;

        Vector2 currentPos = GetCurrentPosition();
        bool leftButtonPressed = false;
        
        // Обработка для типов нажатия (только нажал, уже зажато и двигаем, отпустил)

        if (_mouse != null)
        {
            leftButtonPressed = _mouse.leftButton.isPressed;
            if (_mouse.leftButton.wasPressedThisFrame)
            {
                _isDragging = true;
                OnPointerDown?.Invoke(currentPos);
            }
        }
        else if (_touchscreen != null && _touchscreen.primaryTouch.isInProgress)
        {
            var touch = _touchscreen.primaryTouch;
            if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
            {
                _isDragging = true;
                OnPointerDown?.Invoke(currentPos);
            }
            leftButtonPressed = touch.isInProgress;
        }

        if (_isDragging && leftButtonPressed)
        {
            Vector2 delta = _mouse != null ? _mouse.delta.ReadValue() : (_touchscreen != null ? _touchscreen.primaryTouch.delta.ReadValue() : Vector2.zero);
            if (delta != Vector2.zero)
            {
                OnDrag?.Invoke(currentPos);
            }
        }

        bool released = false;
        if (_mouse != null && _mouse.leftButton.wasReleasedThisFrame)
            released = true;
        else if (_touchscreen != null && _touchscreen.primaryTouch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Ended)
            released = true;

        if (released)
        {
            _isDragging = false;
            OnPointerUp?.Invoke(currentPos);
        }
    }

    private void OnDestroy()
    {
        if (_canvasController != null)
            _canvasController.OnSetCanChange -= SetInputEnabled;
    }
}