using UnityEngine;

public class PlayerWalkState : PlayerState
{
    public PlayerWalkState(Player playerController)
        : base(playerController) { }

    public override void Enter()
    {
        animator.SetBool("isRunning", true);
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

        // Player stops moving
        if (!player.HasMoveInput)
            player.ChangeState(player.IdleState);
    }
}
