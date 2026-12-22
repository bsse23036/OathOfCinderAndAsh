using System.Collections.Generic;
using UnityEngine;

public interface IDamageable
{
    void TakeDamage(int amount);
}

public class MeleeAttack : MonoBehaviour
{
    [Header("Hitbox")]
    [SerializeField] Transform attackPoint;
    [SerializeField] Vector2 attackSize = new Vector2(1f, 0.8f);
    [SerializeField] LayerMask enemyLayers;
    [SerializeField] float activeTime = 0.15f;      // how long the hitbox stays live (s)

    [Header("Stats")]
    [SerializeField] int damage = 1;
    [SerializeField] float cooldown = 0.4f;
    [SerializeField] KeyCode attackKey = KeyCode.J;

    [Header("Debug")]
    [SerializeField] SpriteRenderer debugBox;       // child with a Square sprite, disabled by default
    [SerializeField] bool showGizmoInScene = true;

    float nextAttackTime;
    float activeTimer;
    int facing = 1;
    Vector3 attackOffset;
    readonly HashSet<IDamageable> hitThisSwing = new HashSet<IDamageable>();

    void Awake()
    {
        attackOffset = attackPoint.localPosition;

        if (debugBox != null)
            debugBox.enabled = false;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        if (h != 0f)
            facing = (int)Mathf.Sign(h);

        attackPoint.localPosition = new Vector3(Mathf.Abs(attackOffset.x) * facing, attackOffset.y, attackOffset.z);

        if (Input.GetKeyDown(attackKey) && Time.time >= nextAttackTime)
            StartAttack();

        if (activeTimer > 0f)
        {
            activeTimer -= Time.deltaTime;
            CheckHits();
        }

        UpdateDebugBox();
    }

    void StartAttack()
    {
        nextAttackTime = Time.time + cooldown;
        activeTimer = activeTime;
        hitThisSwing.Clear();
    }

    void CheckHits()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(attackPoint.position, attackSize, 0f, enemyLayers);

        foreach (Collider2D hit in hits)
        {
            IDamageable target = hit.GetComponentInParent<IDamageable>();

            // Each target is hit at most once per swing
            if (target != null && hitThisSwing.Add(target))
                target.TakeDamage(damage);
        }
    }

    void UpdateDebugBox()
    {
        if (debugBox == null) return;

        bool active = activeTimer > 0f;
        debugBox.enabled = active;

        if (active)
        {
            debugBox.transform.position = attackPoint.position;
            debugBox.transform.localScale = new Vector3(attackSize.x, attackSize.y, 1f);
        }
    }

    void OnDrawGizmos()
    {
        if (!showGizmoInScene || attackPoint == null) return;

        // Only show the Scene view box while the hitbox is live during play
        if (Application.isPlaying && activeTimer <= 0f) return;

        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireCube(attackPoint.position, attackSize);
    }
}