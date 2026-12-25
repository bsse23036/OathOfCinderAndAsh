using UnityEngine;

public abstract class PlayerState
{
    protected Player player;
    protected Animator animator;
    public PlayerState(Player playerController) {
        player = playerController;
        animator = playerController.animator;
    } 

    public virtual void Enter() {}
    public virtual void Exit() {}
    public virtual void Update() {}
    public virtual void FixedUpdate() {} 
}
