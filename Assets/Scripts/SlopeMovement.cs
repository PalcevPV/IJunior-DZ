using UnityEngine;

[RequireComponent(typeof(GroundProbe))]
public class SlopeMovement : MonoBehaviour
{
    private GroundProbe _probe;

    private void Awake()
    {
        _probe = GetComponent<GroundProbe>();
    }

    public Vector3 CalculateVelocity(Vector3 horizontalVelocity, Bounds bounds, float airborneVerticalSpeed, float maxSlopeAngle)
    {

        if (_probe.TryGetNormal(bounds,out Vector3 normal) && Vector3.Angle(normal, Vector3.up) <= maxSlopeAngle)
        {
            Vector3 direction = Vector3.ProjectOnPlane(horizontalVelocity, normal).normalized;
            return direction * horizontalVelocity.magnitude;
        }

        horizontalVelocity.y = airborneVerticalSpeed;
        return horizontalVelocity;
    }
}