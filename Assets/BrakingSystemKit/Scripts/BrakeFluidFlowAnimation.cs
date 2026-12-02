using System.Collections;
using UnityEngine;

public class BrakeFluidFlowAnimation : MonoBehaviour
{
    [Header("Fluid Flow")]
    public Transform[] flowPoints = new Transform[4];
    public float particleSpeed = 1.2f;
    public float particleInterval = 0.35f;
    public int particlesPerDemo = 12;

    private bool playing;

    [Header("Model Rotation")]
    public Transform brakingModel;
    public bool enableAutoRotation = true;
    public float rotationSpeed = 20f;

    void Update()
    {
        if (brakingModel != null && enableAutoRotation)
        {
            brakingModel.Rotate(
                Vector3.up,
                rotationSpeed * Time.deltaTime,
                Space.World
            );
        }
    }

    public void PlayFlowDemo()
    {
        if (playing) return;

        if (flowPoints == null || flowPoints.Length < 2)
        {
            Debug.LogWarning("Brake flow points are missing.");
            return;
        }

        StartCoroutine(FlowRoutine());
    }

    IEnumerator FlowRoutine()
    {
        playing = true;

        for (int i = 0; i < particlesPerDemo; i++)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            p.name = "BrakeFluidParticle";

            p.transform.localScale = Vector3.one * 0.045f;

            Collider col = p.GetComponent<Collider>();
            if (col) Destroy(col);

            Renderer mr = p.GetComponent<Renderer>();

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");

            if (shader != null)
            {
                mr.material = new Material(shader);
                mr.material.color = new Color(1f, 0.12f, 0.04f);
            }

            StartCoroutine(MoveParticle(p.transform));

            yield return new WaitForSeconds(particleInterval);
        }

        yield return new WaitForSeconds(3f);

        playing = false;
    }

    IEnumerator MoveParticle(Transform t)
    {
        for (int i = 0; i < flowPoints.Length; i++)
        {
            if (!flowPoints[i]) continue;

            while (t != null &&
                   Vector3.Distance(t.position, flowPoints[i].position) > 0.025f)
            {
                t.position = Vector3.MoveTowards(
                    t.position,
                    flowPoints[i].position,
                    particleSpeed * Time.deltaTime
                );

                yield return null;
            }
        }

        if (t != null)
            Destroy(t.gameObject);
    }
}
