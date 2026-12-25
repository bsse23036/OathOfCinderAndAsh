using UnityEngine;

// The rising part of a jump. Hands over to PlayerFallState at the peak.
public class PlayerJumpState : PlayerState
{
    private bool isHolding;   // Space is still extending the jump
    private bool jumpCut;     // Space was released mid-rise
    private float holdTimer;

    public PlayerJumpState(Player playerController)
        : base(playerController) { }

    public override void Enter()
    {
        player.ConsumeJumpRequest();
        player.ConsumeJumpRelease(); // drop any stale release from before this jump

        isHolding = true;
        jumpCut = false;
        holdTimer = 0f;

        // Launch right away: the idle -> Jump transition needs yVelocity > 0
        player.SetVerticalVelocity(player.JumpSpeed);
        animator.SetBool("isJumping", true);
    }

    public override void Update()
    {
        animator.SetBool("isRunning", player.HasMoveInput);

        if (player.VerticalVelocity <= 0f)
            player.ChangeState(player.FallState);
    }

    public override void FixedUpdate()
    {
        // Released Space while the hold was active: cut the rise short
        if (player.ConsumeJumpRelease() && isHolding && player.VerticalVelocity > 0f)
        {
            player.SetVerticalVelocity(player.VerticalVelocity * player.ReleaseCut);
            jumpCut = true;
            isHolding = false;
        }

        // Variable height: ease gravity while Space is held
        if (isHolding)
        {
            holdTimer += Time.fixedDeltaTime;

            if (player.JumpHeld && holdTimer < player.MaxHoldTime && player.VerticalVelocity > 0f)
                player.AddGravity(player.HeldGravityScale - 1f);
            else
                isHolding = false;
        }

        if (player.VerticalVelocity > player.MaxJumpSpeed)
            player.SetVerticalVelocity(player.MaxJumpSpeed);

        // Player handles fast fall when moving down; this covers a cut jump still rising
        if (jumpCut && player.VerticalVelocity >= 0f)
            player.AddGravity(player.FallMultiplier - 1f);
    }
}
