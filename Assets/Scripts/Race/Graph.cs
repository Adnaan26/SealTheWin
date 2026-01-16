using UnityEngine;

public class WaypointGraph : MonoBehaviour
{
        public Waypoint[] allWaypoints;

    private GraphAdjacencyList<Waypoint> graph = new GraphAdjacencyList<Waypoint>();

    void Awake()
    {
        // Add all waypoints as vertices
        foreach (var wp in allWaypoints)
        {
            graph.AddVertex(wp);
        }

        // Add edges based on waypoint connections
        foreach (var wp in allWaypoints)
        {
            foreach (var connected in wp.connectedWaypoints)
            {
                graph.AddEdge(wp, connected);
            }
        }

        Debug.Log($"Graph built with {allWaypoints.Length} waypoints.");
    }
}
