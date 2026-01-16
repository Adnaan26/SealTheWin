using UnityEngine;

public class SpectatorDisbeliefState : SpectatorBaseState
{
    private float timer = 0f;
    private float timeUntilAnimationChange; // time that it will wait before changing animation
    public override void EnterState(SpectatorStateManager spectator)
    {
        timer = 0f;// resets timer
        timeUntilAnimationChange = Random.Range(3f, 5f); // this randomises the time of the animations 
        animator.Play("Surprised");
        Debug.Log("Hello From Disbelief State");
    }
    
    public override void UpdateState(SpectatorStateManager spectator)
    {
        timer += Time.deltaTime;
        if (timer >= timeUntilAnimationChange)
        {
            // this will randomize the animations that get played  
            int choice = Random.Range(0, 3);
            switch (choice)
            {
                case 0: 
                    spectator.SwitchState(spectator.IdleState);
                    break;
                case 1: 
                    spectator.SwitchState(spectator.DisbeliefState);
                    break;
                case 2: 
                    spectator.SwitchState(spectator.ClappingState);
                    break;
                
            }
        }
    }
}
