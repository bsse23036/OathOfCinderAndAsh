using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class HeatBlastBeam : MonoBehaviour
{
    public float maxLifetime = 1.0f;         // how long the beam lasts if it hits nothing
    public float endAnimationLength = 0.3f;  // match the length of the blastEnd clip

    private Animator anim;
    private Rigidbody2D rb;
    private bool hasHit;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, maxLifetime);    // fallback if nothing is hit
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;
        if (other.CompareTag("Player")) return;   // don't hit the player who fired

        hasHit = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Hit");
        Destroy(gameObject, endAnimationLength);
    }
}
