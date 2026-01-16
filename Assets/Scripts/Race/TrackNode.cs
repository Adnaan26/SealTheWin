using UnityEngine;

public class TrackNode : MonoBehaviour
{
    public TrackNode next; 
    public Vector3 position; 

    private void Awake()
    {
        position = transform.position; 
    }
}