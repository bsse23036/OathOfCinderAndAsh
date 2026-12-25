using UnityEngine;
using System;
public class Health : MonoBehaviour
{
    public event Action OnDamage;
    public event Action OnDeath;
    public int max =5 ,current;

    // public int Current => current;
    public int Current => current;
    public int Max => max;

    void Awake()
    {
        current = max;
    }
    public void ChangeHealth(int amount)
    {
        if (current <= 0) return;   // already dead

        current = Mathf.Clamp(current + amount, 0, max);

        if (current == 0) OnDeath?.Invoke();
        else if (amount < 0) OnDamage?.Invoke();
    }
}
