using System.Collections.Generic;
using UnityEngine;

// A box-shaped attack. Used for both the melee swing and the optic blast,
// with different Inspector values on each component.
public class MeleeAttack : MonoBehaviour
{
    [Header("Hitbox")]
    [SerializeField] Transform attackPoint;         // center of the hitbox
    [SerializeField] Vector2 attackSize = new Vector2(1f, 0.8f);
    [SerializeField] LayerMask enemyLayers;

    [Header("Timing")]
    [SerializeField] float startupTime = 0f;        // wind-up before the hitbox goes live (s)
    [SerializeField] float activeTime = 0.15f;      // how long the hitbox stays live (s)
    [SerializeField] float cooldown = 0.4f;         // time between attacks, counted from the key press (s)

    [Header("Stats")]
    [SerializeField] int damage = 1;

    [Header("Debug")]
    [SerializeField] SpriteRenderer debugBox;       // optional
    [SerializeField] bool showGizmoInScene = true;

    float nextAttackTime;
    float startupTimer;
    float activeTimer;
    Vector3 attackOffset;
    readonly HashSet<Health> hitThisSwing = new HashSet<Health>();

    // True during the wind-up and while the hitbox is live
    public bool IsAttacking => startupTimer > 0f || activeTimer > 0f;

    // True only while the hitbox can deal damage
    bool IsLive => startupTimer <= 0f && activeTimer > 0f;

    void Awake()
    {
        attackOffset = attackPoint.localPosition;

        if (debugBox != null)
            debugBox.enabled = false;
    }

    void Update()
    {
        if (startupTimer > 0f)
        {
            startupTimer -= Time.deltaTime;
        }
        else if (activeTimer > 0f)
        {
            activeTimer -= Time.deltaTime;
            CheckHits();
        }

        UpdateDebugBox();
    }

    // Returns true if the attack started, false if still on cooldown
    public bool TryAttack()
    {
        if (Time.time < nextAttackTime) return false;

        nextAttackTime = Time.time + cooldown;
        startupTimer = startupTime;
        activeTimer = activeTime;
        hitThisSwing.Clear();
        return true;
    }

    // 1 = right, -1 = left
    public void SetFacing(int facing)
    {
        attackPoint.localPosition = new Vector3(Mathf.Abs(attackOffset.x) * facing, attackOffset.y, attackOffset.z);
    }

    void CheckHits()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(attackPoint.position, attackSize, 0f, enemyLayers);

        foreach (Collider2D hit in hits)
        {
            Health target = hit.GetComponentInParent<Health>();

            // Each target is hit at most once per attack
            if (target != null && hitThisSwing.Add(target))
                target.ChangeHealth(-damage);   // negative = damage
        }
    }

    void UpdateDebugBox()
    {
        if (debugBox == null) return;

        debugBox.enabled = IsLive;

        if (IsLive)
        {
            debugBox.transform.position = attackPoint.position;
            debugBox.transform.localScale = new Vector3(attackSize.x, attackSize.y, 1f);
        }
    }

    void OnDrawGizmos()
    {
        if (!showGizmoInScene || attackPoint == null) return;

        // During play, only show the box while the hitbox is live
        if (Application.isPlaying && !IsLive) return;

        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireCube(attackPoint.position, attackSize);
    }
}