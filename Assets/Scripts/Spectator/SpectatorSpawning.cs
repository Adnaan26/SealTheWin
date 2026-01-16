using UnityEngine;

public class SpectatorSpawning : MonoBehaviour
{
    [SerializeField] private GameObject spectatorPrefab; // Assign the spectator prefab in the Inspector
    [SerializeField] private int numberOfSpectators = 10; // Number of spectators to spawn
    [SerializeField] private GameObject[] spawnPoints; // Assign spawn points in the Inspector

    void Start()
    {
        SpawnSpectators();
    }

    private void SpawnSpectators()
    {
        if (spectatorPrefab == null)
        {
            Debug.LogError("Spectator prefab is not assigned!");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points assigned!");
            return;
        }

        for (int i = 0; i < numberOfSpectators; i++)
        {
            // Choose a random spawn point
            GameObject randomSpawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            // Instantiate the spectator at the spawn point
           GameObject newSpectator = Instantiate(spectatorPrefab);
            newSpectator.transform.position = spawnPoints[i].transform.position;
            newSpectator.transform.rotation = spawnPoints[i].transform.rotation;
        }

        Debug.Log($"{numberOfSpectators} spectators spawned.");
    }
}
