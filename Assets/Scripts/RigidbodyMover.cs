using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SlopeMovement), typeof(CapsuleCollider))]
[RequireComponent(typeof(StepProbe))]
public class RigidbodyMover : MonoBehaviour
{
    [SerializeField] private Chase _chase;
    [SerializeField] private float _speed = 2.5f;
    [SerializeField] private float _stopDistance = 4f;
    [SerializeField] private float _stepImpulse;

    private SlopeMovement _slopeMovement;
    private Rigidbody _body;
    private CapsuleCollider _capsule;
    private StepProbe _stepProbe;
    private float _maxSlopeAngle = 45f;
    private float _sqrStopDistance;
    private bool _isStepImpulseApplied;

    private void Awake()
    {
        _slopeMovement = GetComponent<SlopeMovement>();
        _body = GetComponent<Rigidbody>();
        _capsule = GetComponent<CapsuleCollider>();
        _stepProbe = GetComponent<StepProbe>();

        _sqrStopDistance = _stopDistance * _stopDistance;
    }

    private void FixedUpdate()
    {
        Vector3 chaseVelocity = CalculateChaseVelocity(_body.position, _chase.GetTarget());
        StepProbe.StepResult stepResult = GetStepResult(chaseVelocity);
        float verticalSpeed = _body.linearVelocity.y;

        _body.linearVelocity = CalculateMovementVelocity(chaseVelocity, stepResult, verticalSpeed);
        UpdateStepImpulse(stepResult, verticalSpeed);
    }

    private Vector3 CalculateMovementVelocity(Vector3 velocity, StepProbe.StepResult stepResult, float verticalSpeed)
    {
        if (stepResult == StepProbe.StepResult.Blocked)
            return new Vector3(0f, verticalSpeed, 0f);

        if (_isStepImpulseApplied && verticalSpeed > 0f)
        {
            velocity.y = verticalSpeed;
            return velocity;
        }

        return _slopeMovement.CalculateVelocity(velocity, _capsule.bounds, verticalSpeed, _maxSlopeAngle);
    }

    private void UpdateStepImpulse(StepProbe.StepResult stepResult, float verticalSpeed)
    {
        if (stepResult != StepProbe.StepResult.CanStep)
        {
            if (verticalSpeed <= 0f)
                _isStepImpulseApplied = false;

            return;
        }

        if (_isStepImpulseApplied)
            return;

        _body.AddForce(Vector3.up * _stepImpulse, ForceMode.Impulse);
        _isStepImpulseApplied = true;
    }

    private StepProbe.StepResult GetStepResult(Vector3 velocity)
    {
        if (velocity == Vector3.zero)
            return StepProbe.StepResult.Clear;

        return _stepProbe.CheckStep(velocity.normalized);
    }

    private Vector3 CalculateChaseVelocity(Vector3 position, Vector3 targetPosition)
    {
        Vector3 offset = targetPosition - position;
        offset.y = 0f;

        if (offset.sqrMagnitude <= _sqrStopDistance)
            return Vector3.zero;

        return offset.normalized * _speed;
    }
}