using System.Collections.Generic;
using UnityEngine;

public class TestSpawner : TreeSpawner
{
    [SerializeField] private TestAttacker _attacker;

    private readonly Dictionary<TreeSettings, GameObject> _treeToObject = new();

    public void Spawn(float time)
    {
        Dictionary<Item, uint> inventory = new();
        uint totalDamage = 0;
        uint totalClick = 0;
        float breakTime = 0f;

        while (time > 0)
        {
            time -= Delay.GetValue();

            TreeSettings treeSettings = TreePool.GetValue();

            GameObject tree;
            if (!_treeToObject.ContainsKey(treeSettings))
            {
                tree = CreateTree(treeSettings);
                tree.GetComponent<Death>().enabled = false;
                tree.GetComponent<DeathEffect>().enabled = false;
                _treeToObject.Add(treeSettings, tree);
            }
            else
            {
                tree = CreateTree(treeSettings, _treeToObject[treeSettings]);
            }

            Health health = tree.GetComponent<Health>();

            var info = _attacker.Kill(health);
            totalClick += info.ClickCount;
            breakTime += info.Time;

            if (health.IsAlive)
                continue;

            if (tree.TryGetComponent(out Inventory drops))
                foreach (var drop in drops)
                    if (inventory.ContainsKey(drop))
                        inventory[drop] += drops.CountOf(drop);
                    else
                        inventory.Add(drop, drops.CountOf(drop));

            totalDamage += (uint)treeSettings.Health;
        }

        string answer = "";
        foreach (var pair in inventory)
            answer += $"{totalDamage}\t{pair.Key.name}\t{pair.Value}\n";

        GUIUtility.systemCopyBuffer = answer;
    }

    private void OnEnable() { }

    private void OnDisable() { }
}