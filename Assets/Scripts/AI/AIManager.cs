using UnityEngine;

public class AIManager : MonoBehaviour
{
    public LinkedListAI<Transform> waypoints = new LinkedListAI<Transform>();

    void Awake()
    {
        //Finds the waypoints by the tags and adds them to a list
        GameObject[] waypointObjects = GameObject.FindGameObjectsWithTag("Waypoint");

        // Sort waypoints by name so they are in order
        System.Array.Sort(waypointObjects, (a, b) => a.name.CompareTo(b.name));

        //Adds the sorted waypoints to the list
        foreach (GameObject waypointObject in waypointObjects)
        {
            waypoints.AddLast(waypointObject.transform);
        }

        Debug.Log($"AIManager initialized {waypoints.Count} waypoints.");
    }
}