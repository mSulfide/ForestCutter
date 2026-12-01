public static class InventoryWalletExtension
{
    public static bool TryPayCost(this Inventory wallet, Cost cost)
    {
        if (!wallet.IsEnoughMoney(cost))
            return false;
        foreach (ItemCostPair pair in cost)
            wallet.Remove(pair.Item, pair.Cost);
        return true;
    }

    private static bool IsEnoughMoney(this Inventory wallet, Cost cost)
    {
        if (cost == null)
            return false;
        foreach (ItemCostPair pair in cost)
            if (wallet.CountOf(pair.Item) < pair.Cost)
                return false;
        return true;
    }
}