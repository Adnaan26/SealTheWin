using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class AIWaypointSystem : MonoBehaviour
{
    public NavMeshAgent agent;

    [Header("Linear Path")]
    public AIManager aiManager;
    private Node<Transform> currentNode;

    [Header("Waypoint Graph")]
    public Waypoint startingWaypoint;
    private Waypoint currentWaypoint;

    private TrackPosition trackPosition;
    private bool useBranchingPath = false;
    private bool hasStartedLap = false;

    void Start()
    {
        // Detect if the scene uses branching paths
        string currentScene = SceneManager.GetActiveScene().name;
        useBranchingPath = (currentScene == "AdvancedRace");

        trackPosition = GetComponent<TrackPosition>();

        if (useBranchingPath)
        {
            var graph = FindFirstObjectByType<WaypointGraph>();
            if (graph == null || graph.allWaypoints.Length == 0)
            {
                Debug.LogWarning("No graph or waypoints found.");
                return;
            }

            startingWaypoint = graph.allWaypoints[0];
            currentWaypoint = startingWaypoint;
            agent.SetDestination(currentWaypoint.transform.position);
        }
        else
        {
            aiManager = FindFirstObjectByType<AIManager>();
            if (aiManager == null || aiManager.waypoints == null || aiManager.waypoints.Head == null)
            {
                Debug.LogWarning("AIManager or waypoints not found.");
                return;
            }

            currentNode = aiManager.waypoints.Head;
            Debug.Log($"[Start] Linear path: Current Node is {currentNode.Value.name}");
            agent.SetDestination(currentNode.Value.position);
        }
    }

    void Update()
    {
        if (agent.velocity.sqrMagnitude > 0.1f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(agent.velocity.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Waypoint")) return;

        // --- Branching path logic ---
        if (useBranchingPath && currentWaypoint != null && other.transform == currentWaypoint.transform)
        {
            trackPosition?.OnWaypointPassed();

            // Lap completed if looping back to start
            if (currentWaypoint == startingWaypoint)
            {
                if (hasStartedLap)
                {
                    Debug.Log($"Lap completed by {gameObject.name}");
                    trackPosition?.OnLapCompleted();
                }
                else
                {
                    hasStartedLap = true; // Now start counting laps
                }
            }

            MoveToNextGraphWaypoint();
        }

        // --- Linear path logic ---
        else if (!useBranchingPath && currentNode != null && other.transform == currentNode.Value)
        {
            trackPosition?.OnWaypointPassed();

            // Lap completed if looping back to first node
            if (currentNode.Value == aiManager.waypoints.Head.Value)
            {
                if (hasStartedLap)
                {
                    trackPosition?.OnLapCompleted();
                }
                else
                {
                    hasStartedLap = true;
                }
            }

            MoveToNextLinearWaypoint();
        }
    }

    private void MoveToNextLinearWaypoint()
    {
        currentNode = currentNode.Next ?? aiManager.waypoints.Head;
        if (currentNode != null)
        {
            agent.SetDestination(currentNode.Value.position);
        }
    }

    private void MoveToNextGraphWaypoint()
    {
        if (currentWaypoint.connectedWaypoints.Count == 0)
        {
            Debug.Log("No more connected waypoints. Stopping.");
            return;
        }

        if (currentWaypoint.connectedWaypoints.Count == 1)
        {
            currentWaypoint = currentWaypoint.connectedWaypoints[0];
        }
        else
        {
            int index = Random.Range(0, currentWaypoint.connectedWaypoints.Count);
            currentWaypoint = currentWaypoint.connectedWaypoints[index];
        }

        agent.SetDestination(currentWaypoint.transform.position);
    }

    public Transform GetCurrentWaypointTransform()
    {
        if (useBranchingPath)
        {
            return currentWaypoint?.transform;
        }
        else
        {
            return currentNode?.Value;
        }
    }
}
