using UnityEngine;

[RequireComponent(typeof(RaycastHandler))]
public class StepProbe : MonoBehaviour
{
    [SerializeField] private Transform _lowerRayOrigin;
    [SerializeField] private Transform _upperRayOrigin;
    [SerializeField] private float _rayDistance = 0.5f;

    private RaycastHandler _raycastHandler;

    private void Awake()
    {
        _raycastHandler = GetComponent<RaycastHandler>();
    }

    public enum StepResult
    {
        Clear,
        CanStep,
        Blocked
    }

    public StepResult CheckStep(Vector3 direction)
    {
        if (!_raycastHandler.TryCast(_lowerRayOrigin.position, direction, _rayDistance, out _))
            return StepResult.Clear;

        if (_raycastHandler.TryCast(_upperRayOrigin.position, direction, _rayDistance, out _))
            return StepResult.Blocked;

        return StepResult.CanStep;
    }
}
