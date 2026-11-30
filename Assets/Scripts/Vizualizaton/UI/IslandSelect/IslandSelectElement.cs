using System.Collections.Generic;
using UnityEngine;

public class IslandSelectElement : MonoBehaviour
{
    [SerializeField] private WaysFromIsland _ways;
    [SerializeField] private EGameLevel _island;
    [SerializeField] private GameObject _lock;

    public void SelectIsland()
    {
        if (Context.Exist() && Context.Game.IsPlaying())
            Context.Game.LoadLevel(_island);
    }

    public void PayUnlock(Inventory wallet)
    {
        _ways.PayWay(wallet, _island);
    }

    private void UpdateState(EWayState state)
    {
        switch (state)
        {
            case EWayState.Disable:
                gameObject.SetActive(false);
                break;
            case EWayState.Enable:
                gameObject.SetActive(true);
                _lock.SetActive(false);
                break;
            case EWayState.Lock:
                gameObject.SetActive(true);
                _lock.SetActive(true);
                break;
        }
    }

    private void UpdateState() => UpdateState(_ways.CheckState(_island));

    private void UpdateHandler(EGameLevel island)
    {
        if (island == _island)
            UpdateState();
    }

    private void Start()
    {
        UpdateState();
    }

    private void OnEnable()
    {
        _ways.OnUpdate += UpdateHandler;
    }

    private void OnDisable()
    {
        _ways.OnUpdate -= UpdateHandler;
    }
}
