using System;
using System.Collections.Generic;

[Serializable]
public struct PlayerData
{
    public Dictionary<string, uint> Inventory;
    public List<EGameLevel> Ways;
}