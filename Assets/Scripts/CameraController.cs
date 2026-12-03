
using UnityEngine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    public Transform cameraTransform;

    public float moveDuration = 1.5f;

    private Coroutine moveRoutine;

    public void MoveTo(Transform target)
    {
        if (target == null)
            return;

        MoveToPosition(target.position, target.rotation);
    }

    public void MoveToPosition(
        Vector3 position,
        Quaternion rotation)
    {
        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        moveRoutine = StartCoroutine(
            MoveCamera(position, rotation)
        );
    }



    IEnumerator MoveCamera(
        Vector3 targetPosition,
        Quaternion targetRotation)
    {
        Vector3 startPosition = cameraTransform.position;
        Quaternion startRotation = cameraTransform.rotation;

        float elapsed = 0;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / moveDuration
            );

            float smoothT = Mathf.SmoothStep(0, 1, t);

            cameraTransform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                smoothT
            );

            cameraTransform.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                smoothT
            );

            yield return null;
        }

        cameraTransform.position = targetPosition;
        cameraTransform.rotation = targetRotation;

        moveRoutine = null;
    }
}