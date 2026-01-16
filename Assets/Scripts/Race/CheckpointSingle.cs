using UnityEngine;

public class CheckpointSingle : MonoBehaviour
{
    private TrackCheckpoints trackCheckpoints;
    private void OnTriggerEnter(Collider other)
    {

        if (other.TryGetComponent<CharacterControllerClass>(out CharacterControllerClass player))
        {
            trackCheckpoints.PlayerThroughCheckpoint(this); 
        }
    }
    public void SetTrackCheckpoints(TrackCheckpoints trackCheckpoints)
    {
        this.trackCheckpoints = trackCheckpoints; 
    }
}
