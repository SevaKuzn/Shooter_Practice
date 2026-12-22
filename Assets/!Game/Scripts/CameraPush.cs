using UnityEngine;

public class FPSCameraPush : MonoBehaviour
{
    [SerializeField] private Transform playerHead;
    [SerializeField] private Vector3 cameraOffset;
    [SerializeField] private float pushRadius;
    [SerializeField] private float smoothSpeed;
    [SerializeField] private LayerMask collisionMask;
    [SerializeField] private Camera cam;
    private Vector3 currentOffset;

    void Start()
    {
        currentOffset = cameraOffset;
    }

    void LateUpdate()
    {

        Vector3 desiredCamPos = playerHead.position + playerHead.TransformDirection(cameraOffset);
        Vector3 direction = desiredCamPos - playerHead.position;
        float maxDist = direction.magnitude;
        if (Physics.SphereCast(playerHead.position, pushRadius, direction.normalized, out RaycastHit hit, maxDist, collisionMask))
        {
            float newDist = Mathf.Max(0.05f, hit.distance - pushRadius);
            desiredCamPos = playerHead.position + direction.normalized * newDist;
        }

        transform.position = Vector3.Lerp(transform.position, desiredCamPos, smoothSpeed * Time.deltaTime);
    }
}