using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float maxSpeed = 8f;
    [SerializeField] float acceleration = 60f;
    [SerializeField] float deceleration = 70f;

    [Header("Jump")]
    [SerializeField] float jumpSpeed = 8f;          // instant upward speed on press (m/s)
    [SerializeField] float heldGravityScale = 0.5f; // gravity multiplier while rising with Space held (1 = normal)
    [SerializeField] float maxHoldTime = 0.35f;     // how long holding Space can extend the jump
    [SerializeField] float maxJumpSpeed = 14f;      // hard cap on upward speed (m/s)
    [SerializeField] float releaseCut = 0.5f;       // fraction of upward speed kept on release
    [SerializeField] float fallMultiplier = 2.2f;   // gravity multiplier when falling or after release
    [SerializeField] float coyoteTime = 0.1f;
    [SerializeField] float jumpBuffer = 0.12f;
    
    [Header("Animation")]
    [SerializeField] public Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    Rigidbody2D rb;

    [Header("Inputs")]
    public float moveInput;
    public bool isGrounded;
    public bool jumpQueued;
    public bool jumpHeld;
    public bool jumpReleased;   // true on the frame Space goes up
    public bool isJumping;
    public bool jumpCut;        // true after releasing Space mid-rise, until the peak
    public float holdTimer;
    public float lastGroundedTime = -1f, lastPressedTime = -1f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        jumpHeld = Input.GetKey(KeyCode.Space);

        if (Input.GetKeyUp(KeyCode.Space))
            jumpReleased = true;

        if (!jumpQueued && isGrounded && rb.linearVelocity.y <= 0f)
            lastGroundedTime = Time.time;

        if (Input.GetKeyDown(KeyCode.Space))
            lastPressedTime = Time.time;

        bool canJump  = Time.time - lastGroundedTime <= coyoteTime;
        bool wantJump = Time.time - lastPressedTime  <= jumpBuffer;
        if (canJump && wantJump)
        {
            jumpQueued = true;
            lastGroundedTime = lastPressedTime = -1f;
        }
        animator.SetBool("isRunning", moveInput != 0);
        animator.SetBool("isJumping", !isGrounded);
	animator.SetFloat("yVelocity", rb.linearVelocity.y);
        FlipSpriteRenderer(moveInput);
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        // Horizontal movement (force-based)
        float targetX = moveInput * maxSpeed;
        float velocityDelta = targetX - rb.linearVelocity.x;

        bool hasInput = Mathf.Abs(moveInput) > 0.001f;
        float rate = hasInput ? acceleration : deceleration;

        float desiredAccel = Mathf.Clamp(velocityDelta * rate, -rate * maxSpeed, rate * maxSpeed);
        rb.AddForce(new Vector2(desiredAccel * rb.mass, 0f), ForceMode2D.Force);

        // Start jump
        if (jumpQueued)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
            isJumping = true;
            jumpCut = false;
            holdTimer = 0f;
            jumpQueued = false;
        }

        // Released Space while rising: cut the rise and switch to fast-fall gravity
        if (jumpReleased)
        {
            if (isJumping && rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * releaseCut);
                jumpCut = true;
            }
            isJumping = false;
            jumpReleased = false;
        }

        // Variable height: ease gravity while Space is held during the rise
        if (isJumping)
        {
            holdTimer += dt;

            if (jumpHeld && holdTimer < maxHoldTime && rb.linearVelocity.y > 0f)
            {
                float gravityReduction = 1f - heldGravityScale;
                rb.AddForce(Vector2.up * -Physics2D.gravity.y * rb.gravityScale * gravityReduction * rb.mass,
                            ForceMode2D.Force);
            }
            else
            {
                isJumping = false;
            }
        }

        // Hard cap on upward speed
        if (rb.linearVelocity.y > maxJumpSpeed)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxJumpSpeed);

        // Once past the peak, the cut no longer matters
        if (rb.linearVelocity.y <= 0f)
            jumpCut = false;

        // Fast fall: applies while falling, or while rising after releasing Space
        bool fastGravity = rb.linearVelocity.y < 0f || jumpCut;
        if (fastGravity)
            rb.AddForce(Physics2D.gravity * rb.gravityScale * (fallMultiplier - 1f) * rb.mass,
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

    void FlipSpriteRenderer(float x)
    {
        if (x > 0)
            spriteRenderer.flipX = false;
        else if (x < 0)
            spriteRenderer.flipX = true;
    }
}