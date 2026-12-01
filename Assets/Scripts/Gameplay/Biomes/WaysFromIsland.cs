using System;
using System.Collections.Generic;
using UnityEngine;

public class WaysFromIsland : MonoBehaviour
{
    [SerializeField] private List<LevelValuePair<Cost>> _ways = new();

    private readonly HashSet<EGameLevel> _purchaseWays = new();

    public event Action<EGameLevel> OnUpdate;

    public void AddPurchaseWay(EGameLevel way)
    {
        if (_purchaseWays.Add(way))
            OnUpdate?.Invoke(way);
    }

    public Cost GetCost(EGameLevel way) => _ways.Find(pair => pair.Level == way).Value;

    public EWayState CheckState(EGameLevel way)
    {
        Cost cost = GetCost(way);
        EGameLevel? current = Context.Exist() && Context.Game.IsPlaying() ? Context.Game.State.Level : null;
        return cost == null || current.HasValue && current.Value == way ? EWayState.Disable : (cost.IsFree() || _purchaseWays.Contains(way) ? EWayState.Enable : EWayState.Lock);
    }

    public IEnumerable<EGameLevel> GetPurchaseWays() => _purchaseWays;

    public void PayWay(Inventory wallet, EGameLevel way)
    {
        Cost cost = _ways.Find(pair => pair.Level == way).Value;

        if (cost == null)
            return;

        if (wallet.TryPayCost(cost))
        {
            _purchaseWays.Add(way);

            OnUpdate?.Invoke(way);
        }
    }
}