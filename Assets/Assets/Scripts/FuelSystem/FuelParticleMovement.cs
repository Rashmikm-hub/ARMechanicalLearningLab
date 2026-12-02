using UnityEngine;

public class FuelParticleMovement : MonoBehaviour
{
    private Transform[] points;
    private float speed;
    private int currentPoint = 1;

    public void SetPath(Transform[] path, float movementSpeed)
    {
        points = path;
        speed = movementSpeed;
    }

    void Update()
    {
        if (points == null || currentPoint >= points.Length)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            points[currentPoint].position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position,
            points[currentPoint].position) < 0.03f)
        {
            currentPoint++;
        }
    }
}