using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class UIWindowManager : MonoBehaviour
{
    [SerializeField] private Controller _controller;
    [SerializeField] private Player _player;

    private UIWindow _window = null;
    private PointerEventData _pointer;

    public void OpenWindow(UIWindow window)
    {
        if (_window == window)
            return;

        if (_window != null)
            CloseWindow();

        _window = window;
        _window.CloseRequested += WindiowCloseRequsetHandler;
        _window.OnOpen();

        _controller.SetState(EControllerState.UI);
    }

    public void CloseWindow()
    {
        if (_window != null)
        {
            _window.CloseRequested -= WindiowCloseRequsetHandler;
            _window.OnClose();
            _window = null;
        }

        _controller.SetState(EControllerState.Player);
    }

    private void WindiowCloseRequsetHandler() => CloseWindow();

    private bool RaycastWindow()
    {
        List<RaycastResult> results = new();
        EventSystem.current.RaycastAll(_pointer, results);
        foreach (RaycastResult result in results)
            if (result.gameObject.TryGetComponent(out UIWindow window) && window == _window)
                return true;
        return false;
    }

    private void SubmitHandler(InputAction.CallbackContext context)
    {
        if (_window != null)
        {
            _window.Submit();
        }
    }

    private void CancelHandler(InputAction.CallbackContext context)
    {
        if (_window != null)
        {
            _window.Cancel();
        }
    }

    private void PointHandler(InputAction.CallbackContext context)
    {
        if (_pointer != null)
            _pointer.position = context.ReadValue<Vector2>();
    }

    private void ClickHandler(InputAction.CallbackContext context)
    {
        if (context.control is ButtonControl button && button.wasPressedThisFrame && !RaycastWindow())
        {
            CloseWindow();
        }
    }

    private void Start()
    {
        _pointer = new(EventSystem.current);
    }

    private void OnEnable()
    {
        _controller.Actions.UI.Submit.performed += SubmitHandler;
        _controller.Actions.UI.Cancel.performed += CancelHandler;
        _controller.Actions.UI.Click.performed += ClickHandler;
        _controller.Actions.UI.Point.performed += PointHandler;
    }

    private void OnDisable()
    {
        _controller.Actions.UI.Submit.performed -= SubmitHandler;
        _controller.Actions.UI.Cancel.performed -= CancelHandler;
        _controller.Actions.UI.Click.performed -= ClickHandler;
        _controller.Actions.UI.Point.performed -= PointHandler;
    }
}