using UnityEngine;

public class EngineBlockController : MonoBehaviour
{
    public Transform engineBlock;
    public Vector3 openPosition = new Vector3(3f, 0f, 0f);
    public float moveSpeed = 2f;

    private Vector3 originalPosition;
    private bool isRemoved = false;

    void Start()
    {
        if (engineBlock != null)
        {
            originalPosition = engineBlock.localPosition;
        }
    }

    public void ToggleEngineBlock()
    {
        if (engineBlock == null) return;

        isRemoved = !isRemoved;

        StopAllCoroutines();
        StartCoroutine(MoveEngineBlock());
    }

    System.Collections.IEnumerator MoveEngineBlock()
    {
        Vector3 targetPosition = isRemoved ? openPosition : originalPosition;

        while (Vector3.Distance(engineBlock.localPosition, targetPosition) > 0.01f)
        {
            engineBlock.localPosition = Vector3.MoveTowards(
                engineBlock.localPosition,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        engineBlock.localPosition = targetPosition;
    }
}