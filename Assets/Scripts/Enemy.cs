using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Animator animator;
    public Health health;

    private void OnEnable()
    {
        health.OnDamage += handleDamage;
    }

    private void OnDisable()
    {
        health.OnDamage -= handleDamage;
    }   

    void handleDamage()
    {
        animator.SetTrigger("isDamaged");
    }
}
