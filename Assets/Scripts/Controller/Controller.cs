using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Controller : MonoBehaviour
{
    private InputSystem_Actions _actions;
    private EControllerState _currentState;

    public InputSystem_Actions Actions => _actions;

    public void SetState(EControllerState state)
    {
        if (_currentState == state)
            return;

        switch (state)
        {
            case EControllerState.Player:
                _actions.UI.Disable();
                _actions.Player.Enable();
                break;
            case EControllerState.UI:
                _actions.Player.Disable();
                _actions.UI.Enable();
                break;
            default:
                _actions.Player.Disable();
                _actions.UI.Disable();
                break;
        }

        _currentState = state;
    }

    private void Awake()
    {
        _actions = new();
    }
}