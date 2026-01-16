using UnityEngine;

public class ConcreteAIRacerFactory : MonoBehaviour
{
    public GameObject slowRacerPrefab;
    public GameObject mediumRacerPrefab;
    public GameObject fastRacerPrefab;

    private ConcreteAIRacerImplementation factoryImplementation;

    private void Awake()
    {
        factoryImplementation = new ConcreteAIRacerImplementation(slowRacerPrefab, mediumRacerPrefab, fastRacerPrefab);
    }

    public AIRacerBase CreateRacer(string racerType, Vector3 position, Quaternion rotation)
    {
        return factoryImplementation.CreateRacer(racerType, position, rotation);
    }
}