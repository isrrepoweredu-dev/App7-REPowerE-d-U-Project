using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moveobject : MonoBehaviour
{
    public Transform targetObject;

    public enum MoveAxis
    {
        X,
        Y,
        Z
    }

    public MoveAxis moveAxis = MoveAxis.Z;
    public float moveDistance = 0.5f;
    public float moveDuration = 1f;

    private bool isMoving = false;

    public void MoveOut()
    {
        if (targetObject == null || isMoving) return;

        StartCoroutine(MoveAndHide());
    }

    private IEnumerator MoveAndHide()
    {
        isMoving = true;

        Vector3 startPos = targetObject.position;
        Vector3 endPos = startPos;

        switch (moveAxis)
        {
            case MoveAxis.X:
                endPos += new Vector3(moveDistance, 0f, 0f);
                break;

            case MoveAxis.Y:
                endPos += new Vector3(0f, moveDistance, 0f);
                break;

            case MoveAxis.Z:
                endPos += new Vector3(0f, 0f, moveDistance);
                break;
        }

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;

            targetObject.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        targetObject.position = endPos;

        // Disable object after movement completes
        targetObject.gameObject.SetActive(false);

        isMoving = false;
    }
}
