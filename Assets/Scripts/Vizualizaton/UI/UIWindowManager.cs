using UnityEngine;
using UnityEngine.InputSystem;

public class UIWindowManager : MonoBehaviour
{
    [SerializeField] private Player _player;

    private InputSystem_Actions _actions;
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

        _player.Disable();
        _actions.UI.Enable();
    }

    public void CloseWindow()
    {
        if (_window != null)
        {
            _window.CloseRequested -= WindiowCloseRequsetHandler;
            _window.OnClose();
            _window = null;
        }

        _actions.UI.Disable();
        _player.Enable();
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

    private void Awake()
    {
        _actions = new();
    }

    private void OnEnable()
    {
        _actions.UI.Submit.performed += SubmitHandler;
        _actions.UI.Cancel.performed += CancelHandler;
    }

    private void OnDisable()
    {
        _actions.UI.Submit.performed -= SubmitHandler;
        _actions.UI.Cancel.performed -= CancelHandler;
    }
}