using UnityEngine;

public class FuelFlowAnimation : MonoBehaviour
{
    [Header("Fuel Flow Points")]
    public Transform[] flowPoints;

    [Header("Fuel Particle")]
    public GameObject fuelParticlePrefab;

    [Header("Animation Settings")]
    public float flowSpeed = 1.5f;
    public float delayBetweenParticles = 0.4f;

    private void Start()
    {
        if (flowPoints == null || flowPoints.Length < 2 ||
            fuelParticlePrefab == null)
        {
            Debug.LogWarning("Assign fuel flow points and particle prefab.");
            return;
        }

        InvokeRepeating(
            nameof(CreateFuelParticle),
            0.5f,
            delayBetweenParticles
        );
    }

    void CreateFuelParticle()
    {
        GameObject particle = Instantiate(
            fuelParticlePrefab,
            flowPoints[0].position,
            Quaternion.identity
        );

        FuelParticleMovement movement =
            particle.AddComponent<FuelParticleMovement>();

        movement.SetPath(flowPoints, flowSpeed);
    }
}