using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(MeleeAttack))]
public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float maxSpeed = 8f;
    [SerializeField] float acceleration = 60f;
    [SerializeField] float deceleration = 70f;

    // Inputs
    public float MoveInput { get; private set; }
    public bool HasMoveInput => Mathf.Abs(MoveInput) > 0.001f;
    public bool JumpHeld { get; private set; }
    public bool JumpQueued { get; private set; }
    public bool JumpReleased { get; private set; }

    [Header("Components")]
    Rigidbody2D rb;
    MeleeAttack meleeAttack;                        // found automatically on this GameObject
    public Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Attack")]
    [SerializeField] KeyCode attackKey = KeyCode.J;
    [SerializeField] MeleeAttack opticBlast;        // drag the OpticBlast child here
    [SerializeField] KeyCode blastKey = KeyCode.K;

    public bool IsGrounded { get; private set; }
    public float VerticalVelocity => rb.linearVelocity.y;

    [Header("Jump")]
    [SerializeField] float jumpSpeed = 8f;          // instant upward speed on press (m/s)
    [SerializeField] float heldGravityScale = 0.5f; // gravity multiplier while rising with Space held (1 = normal)
    [SerializeField] float maxHoldTime = 0.2f;      // how long holding Space can extend the jump
    [SerializeField] float maxJumpSpeed = 14f;      // hard cap on upward speed (m/s)
    [SerializeField] float releaseCut = 0.5f;       // fraction of upward speed kept on release
    [SerializeField] float fallMultiplier = 2.2f;   // gravity multiplier when falling or after release
    [SerializeField] float coyoteTime = 0.1f;
    [SerializeField] float jumpBuffer = 0.12f;

    public float JumpSpeed => jumpSpeed;
    public float HeldGravityScale => heldGravityScale;
    public float MaxHoldTime => maxHoldTime;
    public float MaxJumpSpeed => maxJumpSpeed;
    public float ReleaseCut => releaseCut;
    public float FallMultiplier => fallMultiplier;

    private float lastGroundedTime = -1f;
    private float lastPressedTime = -1f;

    // FSM
    private PlayerState currentState;

    public PlayerIdleState IdleState { get; private set; }
    public PlayerWalkState WalkState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerFallState FallState { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        meleeAttack = GetComponent<MeleeAttack>();

        IdleState = new PlayerIdleState(this);
        WalkState = new PlayerWalkState(this);
        JumpState = new PlayerJumpState(this);
        FallState = new PlayerFallState(this);

        ChangeState(IdleState);
    }

    private void Update()
    {
        MoveInput = Input.GetAxisRaw("Horizontal");
        JumpHeld = Input.GetKey(KeyCode.Space);

        // Before the attacks, so they always use the current direction
        UpdateFacing(MoveInput);

        if (Input.GetKeyUp(KeyCode.Space))
            JumpReleased = true;

        // Coyote time
        if (!JumpQueued && IsGrounded && rb.linearVelocity.y <= 0f)
            lastGroundedTime = Time.time;

        if (Input.GetKeyDown(KeyCode.Space))
            lastPressedTime = Time.time;

        bool canJump = Time.time - lastGroundedTime <= coyoteTime;
        bool wantJump = Time.time - lastPressedTime <= jumpBuffer;

        if (canJump && wantJump)
        {
            JumpQueued = true;
            lastGroundedTime = -1f;
            lastPressedTime = -1f;
        }

        HandleAttackInput();

        currentState?.Update();

        // After the state update, so a jump started this frame is already included
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    private void FixedUpdate()
    {
        HorizontalMovement();

        currentState?.FixedUpdate();

        // Fast fall
        if (rb.linearVelocity.y < 0f)
            AddGravity(fallMultiplier - 1f);
    }

    // ---------------- ATTACKS ----------------

    private void HandleAttackInput()
    {
        // One attack at a time
        if (meleeAttack.IsAttacking || opticBlast.IsAttacking)
            return;

        // Only animate if the attack really started (not on cooldown)
        if (Input.GetKeyDown(attackKey) && meleeAttack.TryAttack())
            animator.SetTrigger("attack");
        else if (Input.GetKeyDown(blastKey) && opticBlast.TryAttack())
            animator.SetTrigger("opticBlast");
    }

    // ---------------- INPUT HELPERS ----------------

    public void ConsumeJumpRequest()
    {
        JumpQueued = false;
    }

    public bool ConsumeJumpRelease()
    {
        if (!JumpReleased)
            return false;

        JumpReleased = false;
        return true;
    }

    // ---------------- MOVEMENT ----------------

    private void HorizontalMovement()
    {
        float targetX = MoveInput * maxSpeed;
        float velocityDelta = targetX - rb.linearVelocity.x;

        float rate = HasMoveInput ? acceleration : deceleration;

        float desiredAccel = Mathf.Clamp(
            velocityDelta * rate,
            -rate * maxSpeed,
            rate * maxSpeed
        );

        rb.AddForce(
            new Vector2(desiredAccel * rb.mass, 0f),
            ForceMode2D.Force
        );
    }

    public void SetVerticalVelocity(float y)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, y);
    }

    // Adds extra gravity on top of the normal amount (negative values reduce it)
    public void AddGravity(float multiplier)
    {
        rb.AddForce(Physics2D.gravity * (rb.gravityScale * multiplier * rb.mass), ForceMode2D.Force);
    }

    // ---------------- COLLISIONS ----------------

    private void OnCollisionStay2D(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                IsGrounded = true;
                return;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        IsGrounded = false;
    }

    // ---------------- FSM ----------------

    public void ChangeState(PlayerState newState)
    {
        if (currentState == newState)
            return;

        currentState?.Exit();

        currentState = newState;

        currentState.Enter();
    }

    // ---------------- FACING ----------------

    // Flips the sprite and both hitboxes together; keeps the last direction when x is 0
    private void UpdateFacing(float x)
    {
        if (x == 0f) return;

        int facing = x < 0f ? -1 : 1;

        spriteRenderer.flipX = facing < 0;
        meleeAttack.SetFacing(facing);
        opticBlast.SetFacing(facing);
    }
}