using UnityEngine;

[RequireComponent(typeof(RaycastHandler))]
public class GroundProbe : MonoBehaviour
{
    private RaycastHandler _raycastHandler;
    private float _groundProbeExtraDistance = 0.1f;

    private void Awake()
    {
        _raycastHandler = GetComponent<RaycastHandler>();
    }

    public bool TryGetNormal(Bounds bounds, out Vector3 normal)
    {
        float probeDistance = bounds.extents.y + _groundProbeExtraDistance;

        if (_raycastHandler.TryCast(bounds.center, Vector3.down, probeDistance, out RaycastHit hit))
        {
            normal = hit.normal;
            return true;
        }

        normal = Vector3.up;
        return false;
    }
}