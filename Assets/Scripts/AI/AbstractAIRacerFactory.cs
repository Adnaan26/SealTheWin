using UnityEngine;

public abstract class AbstractAIRacerFactory
{
    public abstract AIRacerBase CreateRacer(string racerType, Vector3 position, Quaternion rotation);
}