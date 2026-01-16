using UnityEngine;
using UnityEngine.AI;

public class SlowAIRacer : AIRacerBase
{
    [SerializeField] private NavMeshAgent agent;

    private void Start()
    {
        agent.speed = speed; 
        speed = 4; //The AI's speed
    }

        public override void Move()
        {
             if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending)
        {
            agent.isStopped = true;
        }
        else
        {
            agent.isStopped = false;
        }
        }
    }
