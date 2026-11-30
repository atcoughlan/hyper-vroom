using UnityEngine;
using UnityEngine.XR.Content.Interaction;
using System.Collections;

public class DoorOpener : MonoBehaviour
{
    [SerializeField]
    private XRLever lever;

    private bool lastValue;

    [SerializeField]
    private Vector3 closedPos;

    [SerializeField]
    private Vector3 openPos;

    [SerializeField]
    private float moveDuration;

    private Coroutine moveCoroutine;

    void Start()
    {
        lastValue = lever.Value;
    }

    void Update()
    {
        bool isOpening = lever.Value;
        if (isOpening == lastValue)
        {
            return;
        }

        lastValue = isOpening;

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        moveCoroutine = StartCoroutine(Move(isOpening));
    }

    IEnumerator Move(bool isOpening)
    {
        Vector3 startPos = transform.position;
        Vector3 endPos;
        if (isOpening)
        {
            endPos = openPos;
        }
        else
        {
            endPos = closedPos;
        }

        float distance = Vector3.Distance(startPos, endPos);
        float totalDistance = Vector3.Distance(openPos, closedPos);

        float duration = moveDuration * (distance / totalDistance);

        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float percent = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPos, endPos, percent);
            yield return null;
        }
        
        transform.position = endPos;
    }
}
