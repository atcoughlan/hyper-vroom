using System;
using UnityEngine;

public class SanityComponent : MonoBehaviour
{
    /// <summary>
    /// First int is the current sanity level.
    /// Second int is the damage that was applied.
    /// </summary>
    public Action<int, int> OnSanityDamaged;
    public Action OnSanityReachedZero;

    [SerializeField] private int SanityLevel = 100;

    public void DamageSanity(int damage)
    {
        SanityLevel -= damage;

        OnSanityDamaged?.Invoke(SanityLevel, damage);

        if (SanityLevel <= 0)
        {
            OnSanityReachedZero?.Invoke();
        }
    }
}
