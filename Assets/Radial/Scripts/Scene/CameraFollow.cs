using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float verticalOffset = 3f;
    [SerializeField, Min(0.01f)] private float smoothTime = 0.15f;

    private Vector3 _smoothVelocity;

    private void LateUpdate()
    {
        if (!target) return;

        Vector3 desiredPosition = new Vector3(
            transform.position.x,
            target.position.y + verticalOffset,
            transform.position.z);

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref _smoothVelocity,
            smoothTime);
    }
}