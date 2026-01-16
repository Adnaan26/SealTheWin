using UnityEngine;

public abstract class SpectatorBaseState 
{
    // This will serve as the abstract state 
    public Animator animator; 
   
    public void SetAnimator(Animator anim)
    {
        animator = anim;
    }
    public abstract void EnterState(SpectatorStateManager spectator);

    public abstract void UpdateState(SpectatorStateManager spectator);
    
}
