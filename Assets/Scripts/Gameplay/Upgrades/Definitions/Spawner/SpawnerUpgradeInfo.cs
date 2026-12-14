using RandMath;
using System;

[Serializable]
public class SpawnerUpgradeInfo
{
    public float Delay = 5f;
    public int MaxCount = 3;
    public RandomValue<TreeSettings> TreePool;
}