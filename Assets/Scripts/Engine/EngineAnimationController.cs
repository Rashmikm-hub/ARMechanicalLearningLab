using UnityEngine;

public class EngineAnimationController : MonoBehaviour
{
    [Header("Engine Parts")]
    public Transform[] pistons;
    public Transform crankshaft;
    public Transform camshaft;

    [Header("Animation Settings")]
    public float pistonMovement = 0.15f;
    public float engineSpeed = 2f;

    public Vector3 pistonAxis = Vector3.up;
    public Vector3 crankshaftAxis = Vector3.forward;
    public Vector3 camshaftAxis = Vector3.forward;

    private Vector3[] originalPositions;
    private Quaternion originalCrankRotation;
    private Quaternion originalCamRotation;

    private bool isRunning = false;
    private float elapsedTime = 0f;

    void Start()
    {
        originalPositions = new Vector3[pistons.Length];

        for (int i = 0; i < pistons.Length; i++)
        {
            if (pistons[i] != null)
                originalPositions[i] = pistons[i].localPosition;
        }

        if (crankshaft != null)
            originalCrankRotation = crankshaft.localRotation;

        if (camshaft != null)
            originalCamRotation = camshaft.localRotation;
    }

    void Update()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime * engineSpeed;

        for (int i = 0; i < pistons.Length; i++)
        {
            if (pistons[i] == null) continue;

            float phase = i * Mathf.PI / 2f;

            float movement = Mathf.Sin(elapsedTime + phase)
                             * pistonMovement;

            pistons[i].localPosition =
                originalPositions[i] + pistonAxis.normalized * movement;
        }

        float angle = elapsedTime * Mathf.Rad2Deg;

        if (crankshaft != null)
        {
            crankshaft.localRotation =
                originalCrankRotation *
                Quaternion.AngleAxis(angle, crankshaftAxis.normalized);
        }

        if (camshaft != null)
        {
            camshaft.localRotation =
                originalCamRotation *
                Quaternion.AngleAxis(angle * 0.5f, camshaftAxis.normalized);
        }
    }

    public void StartEngine()
    {
        isRunning = true;
    }

    public void StopEngine()
    {
        isRunning = false;
    }
}