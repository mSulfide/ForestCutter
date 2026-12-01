using TMPro;
using UnityEngine;

public class UpgradeLot : MonoBehaviour
{
    public delegate void DealAction(DealInfo info);

    [SerializeField] private TextMeshProUGUI _text;

    private PriceList _costs;
    private UpgradeApplier _upgrader;

    public event DealAction OnDeal;

    public void Init(PriceList costs, UpgradeApplier upgrader)
    {
        _costs = costs;
        _upgrader = upgrader;

        _text.text = _costs.Message;
    }

    public Cost GetCost(int level) => 0 <= level && level < Mathf.Min(_costs.Count, _upgrader.MaxLevel + 1) ? _costs[level] : null;

    public Cost GetNextLevelCost() => GetCost(_upgrader.Level + 1);

    public void PayLevelUp(Inventory wallet)
    {
        Cost cost = GetNextLevelCost();
        if (wallet.TryPayCost(cost))
        {
            _upgrader.LevelUp();

            DealInfo info = new()
            {
                Cost = cost,
                Level = _upgrader.Level
            };
            OnDeal?.Invoke(info);
        }
    }

    public void PayLevelUp() => PayLevelUp(transform.parent.GetComponent<UpgradeShop>().Wallet);
}