using UnityEngine;

public class SpectatorStateManager : MonoBehaviour
{
   
    // variables to handle the difference between when spectators start animations 
    private float startDelay;
    private float delayTime = 0f;
    private bool started = false; 
    
    public SpectatorIdleState IdleState = new SpectatorIdleState();
    public SpectatorDisbeliefState DisbeliefState = new SpectatorDisbeliefState();
    public SpectatorClappingState ClappingState = new SpectatorClappingState();
    
    SpectatorBaseState currentState;

    void Start()
    {
        Animator anim = GetComponent<Animator>();

        IdleState.SetAnimator(anim);
        DisbeliefState.SetAnimator(anim);
        ClappingState.SetAnimator(anim);

        startDelay = Random.Range(0f, 3f);
        currentState = IdleState;
        
        currentState.UpdateState(this);
    }
    
    void Update()
    {
        if (!started) // this is to randomise the start times between animations 
        {
            delayTime += Time.deltaTime;
            if (delayTime >= startDelay)
            {
                started = true;
                currentState.EnterState(this);
            }
            return;
        }
        currentState.UpdateState(this);
    }

    public void SwitchState(SpectatorBaseState state)
    {
        currentState = state;
        state.EnterState(this);
    }
}
