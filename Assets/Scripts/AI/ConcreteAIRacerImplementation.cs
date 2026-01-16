using UnityEngine;

public class ConcreteAIRacerImplementation : AbstractAIRacerFactory
{
    private GameObject slowRacerPrefab;
    private GameObject mediumRacerPrefab;
    private GameObject fastRacerPrefab;

    public ConcreteAIRacerImplementation(GameObject slowPrefab, GameObject mediumPrefab, GameObject fastPrefab)
    {
        slowRacerPrefab = slowPrefab;
        mediumRacerPrefab = mediumPrefab;
        fastRacerPrefab = fastPrefab;
    }

    public override AIRacerBase CreateRacer(string racerType, Vector3 position, Quaternion rotation)
    {
        GameObject racer = null;

        switch (racerType)
        {
            case "Slow":
                if (slowRacerPrefab == null)
                {
                    break;
                }
                racer = Object.Instantiate(slowRacerPrefab, position, rotation);
                break;

            case "Medium":
                if (mediumRacerPrefab == null)
                {
                    break;
                }
                racer = Object.Instantiate(mediumRacerPrefab, position, rotation);
                break;

            case "Fast":
                if (fastRacerPrefab == null)
                {
                    break;
                }
                racer = Object.Instantiate(fastRacerPrefab, position, rotation);
                break;

            default:
                break;
        }
        return racer?.GetComponent<AIRacerBase>();
    }
}