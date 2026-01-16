using UnityEngine;

public class AIRacerFactory : MonoBehaviour
{
    public ConcreteAIRacerFactory racerFactory; 
    public Transform playerTransform; 
    public int numberOfRacers = 8; // Number of bots to spawn
    public float rowSpacing = 1.5f; // Spacing between rows
    public float lateralSpacing = 1.0f; // Spacing between the racers in the same row

    void Start()
    {
        if (racerFactory != null && playerTransform != null)
        {
            string[] racerTypes = { "Slow", "Medium", "Fast" }; //The types of racers that can spawn

            //The player's position
            Vector3 playerPosition = playerTransform.position;

            int spawnedRacers = 0;

            // Spawns the racers in a grid similar to F1
            for (int row = 0; spawnedRacers < numberOfRacers; row++)
            {
                if (spawnedRacers < numberOfRacers)
                {
                    string randomRacerType = racerTypes[Random.Range(0, racerTypes.Length)];
                    Vector3 spawnPosition = playerPosition + new Vector3(-lateralSpacing, 0, -(row + 1) * rowSpacing);
                    racerFactory.CreateRacer(randomRacerType, spawnPosition, Quaternion.identity);
                    spawnedRacers++;
                }

                if (spawnedRacers < numberOfRacers)
                {
                    string randomRacerType = racerTypes[Random.Range(0, racerTypes.Length)];
                    Vector3 spawnPosition = playerPosition + new Vector3(lateralSpacing, 0, -(row + 1) * rowSpacing);
                    racerFactory.CreateRacer(randomRacerType, spawnPosition, Quaternion.identity);
                    spawnedRacers++;
                }
            }
        }
    }
}
