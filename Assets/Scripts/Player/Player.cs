using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private Controller _controller;
    [SerializeField] private Attacker _attacker;
    [SerializeField] private AutoAttacker _autoAttacker;
    [SerializeField] private DropSelectionArea _selection;

    private Camera _mainCamera;
    private bool _canPickUp = true;
    private Game _game;

    public Vector2 MousePosition { get; private set; }

    public Ray Pointer { get; private set; }

    private Game Game => _game ??= Context.Exist() ? Context.Game : null;

    private void PointHandler(InputAction.CallbackContext context)
    {
        MousePosition = context.ReadValue<Vector2>();
        Pointer = _mainCamera.ScreenPointToRay(MousePosition);

        if (_canPickUp)
            _selection.PickUpByRay(Pointer);
    }

    private void AttackHandler(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!_attacker.TryAttackByRay(Pointer))
                _autoAttacker.StartAttack();
            _canPickUp = false;
        }
        if (context.canceled)
        {
            _autoAttacker.StopAttack();
            _canPickUp = true;
        }
    }

    private void Start()
    {
        _mainCamera = Camera.main;
    }

    private void StartLoadSceneHandler()
    {
        _controller.SetState(EControllerState.None);
    }

    private void EndLoadSceneHandler()
    {
        _controller.SetState(EControllerState.Player);
    }

    private void OnEnable()
    {
        _controller.Actions.Player.Attack.performed += AttackHandler;
        _controller.Actions.Player.Attack.canceled += AttackHandler;
        _controller.Actions.Player.Point.performed += PointHandler;

        Game.OnStartLoadScene += StartLoadSceneHandler;
        Game.OnEndLoadScene += EndLoadSceneHandler;
        Game.OnStart += EndLoadSceneHandler;
        Game.OnStop += StartLoadSceneHandler;
    }

    private void OnDisable()
    {
        _controller.Actions.Player.Attack.performed -= AttackHandler;
        _controller.Actions.Player.Attack.canceled -= AttackHandler;
        _controller.Actions.Player.Point.performed -= PointHandler;

        Game.OnStartLoadScene -= StartLoadSceneHandler;
        Game.OnEndLoadScene -= EndLoadSceneHandler;
        Game.OnStart -= EndLoadSceneHandler;
        Game.OnStop -= StartLoadSceneHandler;
    }
}