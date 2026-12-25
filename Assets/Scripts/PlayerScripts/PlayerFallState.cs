using UnityEngine;

public class PlayerFallState : PlayerState
{
    public PlayerFallState(Player playerController)
        : base(playerController) { }

    public override void Enter()
    {
        // The Animator has no separate falling flag: isJumping means "airborne",
        // and yVelocity < 0 moves it from Jump to Falling.
        animator.SetBool("isJumping", true);
    }

    public override void Update()
    {
        animator.SetBool("isRunning", player.HasMoveInput);

        // Check landing before jumping. A buffered jump then passes through a grounded
        // state for one frame, which clears isJumping so the Animator can leave Falling.
        if (player.IsGrounded)
        {
            if (player.HasMoveInput)
                player.ChangeState(player.WalkState);
            else
                player.ChangeState(player.IdleState);
            return;
        }

        // Coyote-time jump
        if (player.JumpQueued)
            player.ChangeState(player.JumpState);
    }
}
