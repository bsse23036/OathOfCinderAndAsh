using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float maxSpeed = 8f;
    [SerializeField] float acceleration = 60f;
    [SerializeField] float deceleration = 70f;
    [SerializeField] float jumpForce = 10f, fallMultiplier = 2.2f;
    [SerializeField] float coyoteTime = 0.1f;
    float jumpBuffer = 0.12f;
    float lastGroundedTime = -1f, lastPressedTime = -1f;

    Rigidbody2D rb;
    float moveInput;
    bool jumpQueued;
    bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (!jumpQueued && isGrounded && rb.linearVelocity.y <=0f)
        {
            lastGroundedTime = Time.time;
        }

       if (Input.GetKeyDown(KeyCode.Space))
        lastPressedTime = Time.time;

        // Current Time - Last Grounded Time = Aerial Time, or how much time the player has spent in the air
        bool canJump  = Time.time - lastGroundedTime <= coyoteTime;
        bool wantJump = Time.time - lastPressedTime  <= jumpBuffer;
        if (canJump && wantJump)
        {
            jumpQueued = true;
            lastGroundedTime = lastPressedTime = -1f;  // used up
        }
    }

    void FixedUpdate()
    {
        float currentX = rb.linearVelocity.x;
        float targetX = moveInput * maxSpeed;
        float velocityDelta = targetX - currentX;

        bool hasInput = Mathf.Abs(moveInput) > 0.001f;
        float rate = hasInput ? acceleration : deceleration;

        float desiredAccel = Mathf.Clamp(velocityDelta * rate, -rate * maxSpeed, rate * maxSpeed);

        // ForceMode2D has no Acceleration mode, so multiply by mass to get the same behavior
        rb.AddForce(new Vector2(desiredAccel * rb.mass, 0f), ForceMode2D.Force);

        if (jumpQueued)
        {
            Vector2 v = rb.linearVelocity;
            rb.linearVelocity = new Vector2(v.x,0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpQueued = false;
        }
        if (rb.linearVelocity.y < 0f)   // falling: pull harder
        rb.AddForce(Physics2D.gravity * (fallMultiplier - 1f) * rb.mass,
                    ForceMode2D.Force);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }
}