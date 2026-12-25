using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player playerController)
        : base(playerController) { }

    public override void Enter()
    {
        animator.SetBool("isRunning", false);
        animator.SetBool("isJumping", false);
    }

    public override void Update()
    {
        // Jump has priority
        if (player.JumpQueued)
        {
            player.ChangeState(player.JumpState);
            return;
        }

        // Player has left the ground
        if (!player.IsGrounded)
        {
            player.ChangeState(player.FallState);
            return;
        }

        // Player starts moving
        if (player.HasMoveInput)
            player.ChangeState(player.WalkState);
    }
}
