using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(InputHandler), typeof(SlopeMovement))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _strafeSpeed = 4f;

    private SlopeMovement _slopeMovement;
    private CharacterController _controller;
    private InputHandler _input;
    private float _verticalSpeed = -6f;
    private Vector3 _horizontalVelocity;

    private void Awake()
    {
        _slopeMovement = GetComponent<SlopeMovement>();
        _controller = GetComponent<CharacterController>();
        _input = GetComponent<InputHandler>();
    }

    private void Update()
    {
        Vector3 velocity;

        if (_controller.isGrounded)
        {
            Vector2 input = _input.Movement;
            _horizontalVelocity = transform.forward * (input.y * _speed) + transform.right * (input.x * _strafeSpeed);

            velocity = _slopeMovement.CalculateVelocity(_horizontalVelocity, _controller.bounds, _verticalSpeed, _controller.slopeLimit);
        }
        else
        {
            velocity = _horizontalVelocity;
            velocity.y = _verticalSpeed;
        }

        _controller.Move(velocity * Time.deltaTime);
    }
}
