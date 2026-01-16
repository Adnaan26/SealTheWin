using UnityEngine;
using System.Collections.Generic;

public class TrackPosition : MonoBehaviour
{
    public bool isPlayer = false;

    private int waypointsPassed = 0;
    private int currentLap = 1;

    public int currentWaypointIndex = 0;
    private Transform nextWaypoint;
    private AIWaypointSystem aiSystem;

    public RaceManager raceManager;

    public int WaypointsPassed => waypointsPassed;
    public int CurrentLap => currentLap;

    private void Start()
    {
        raceManager = FindFirstObjectByType<RaceManager>();
        aiSystem = FindFirstObjectByType<AIWaypointSystem>();
        nextWaypoint = aiSystem.GetCurrentWaypointTransform();
    }

    public void OnWaypointPassed()
    {
        waypointsPassed++;
        nextWaypoint = aiSystem.GetCurrentWaypointTransform();
    }

    public void OnLapCompleted()
    {
        Debug.Log($"Lap {currentLap} completed by {gameObject.name}");
        currentLap++;
        waypointsPassed = 0;
        raceManager.UpdateUI();
    }

    public float GetDistanceToNextWaypoint()
    {
        if (nextWaypoint == null) return float.MaxValue;
        return Vector3.Distance(transform.position, nextWaypoint.position);
    }
}
