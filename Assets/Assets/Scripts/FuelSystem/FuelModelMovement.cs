using UnityEngine;

public class FuelModelMovement : MonoBehaviour
{
    [Header("Rotation")]
    public float rotationSpeed = 15f;

    [Header("Floating Movement")]
    public bool enableFloating = true;
    public float floatingHeight = 0.04f;
    public float floatingSpeed = 1.2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        // Smooth 360-degree rotation
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.Self
        );

        // Gentle up and down movement
        if (enableFloating)
        {
            float newY = startPosition.y +
                Mathf.Sin(Time.time * floatingSpeed) * floatingHeight;

            transform.localPosition = new Vector3(
                startPosition.x,
                newY,
                startPosition.z
            );
        }
    }
}