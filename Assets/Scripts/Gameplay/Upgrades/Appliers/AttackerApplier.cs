using UnityEngine;

public abstract class AttackerApplier<T, TUpgradeList> : UpgradeApplier<T, TUpgradeList> where TUpgradeList : UpgradeList<T>
{
    [SerializeField] private Attacker _attacker;

    protected Attacker Attacker => _attacker;
}

public abstract class AttackerApplier<T> : AttackerApplier<T, UpgradeList<T>> { }