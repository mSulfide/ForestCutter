using UnityEngine;
using UnityEngine.InputSystem;

public class UIWindowManager : MonoBehaviour
{
    [SerializeField] private Controller _controller;
    [SerializeField] private Player _player;

    private UIWindow _window = null;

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

    private void OnEnable()
    {
        _controller.Actions.UI.Submit.performed += SubmitHandler;
        _controller.Actions.UI.Cancel.performed += CancelHandler;
    }

    private void OnDisable()
    {
        _controller.Actions.UI.Submit.performed -= SubmitHandler;
        _controller.Actions.UI.Cancel.performed -= CancelHandler;
    }
}