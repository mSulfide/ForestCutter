using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class KeyboardBindings : MonoBehaviour
{
    [SerializeField] private Controller _controller;
    [SerializeField] private UnityEvent _onMenu;

    private void MenuHandler(InputAction.CallbackContext context)
    {
        _onMenu?.Invoke();
    }

    private void OnEnable()
    {
        _controller.Actions.Player.Menu.performed += MenuHandler;
    }

    private void OnDisable()
    {
        _controller.Actions.Player.Menu.performed -= MenuHandler;
    }
}