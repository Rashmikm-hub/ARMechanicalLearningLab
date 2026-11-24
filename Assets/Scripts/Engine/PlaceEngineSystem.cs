using UnityEngine;

public class PlaceEngineSystem : MonoBehaviour
{
    public GameObject engineSystem;
    public Camera arCamera;

    public float distanceFromCamera = 1.2f;
    public float heightOffset = -0.2f;

    void Start()
    {
        if (engineSystem == null || arCamera == null)
        {
            Debug.LogError("Engine or AR Camera is missing!");
            return;
        }

        engineSystem.SetActive(true);

        Vector3 position =
            arCamera.transform.position +
            arCamera.transform.forward * distanceFromCamera;

        position.y += heightOffset;

        engineSystem.transform.position = position;

        Vector3 cameraRotation = arCamera.transform.eulerAngles;

        engineSystem.transform.rotation =
            Quaternion.Euler(0, cameraRotation.y, 0);
    }
}