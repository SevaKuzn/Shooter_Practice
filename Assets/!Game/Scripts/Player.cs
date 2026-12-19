using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private CharacterController _controller;
    [SerializeField] private Rigidbody _rigidBody;
    private Vector3 _velocity;
    private float _pitch;
    public Health _health;
    private bool _isGround;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _health = new Health(0, _maxHealth);
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        lookAction.action.Enable();
        jumpAction.action.Enable();
        jumpAction.action.performed += Jump;
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();
        jumpAction.action.performed -= Jump;
    }

    private void Update()
    {
        HandleLook();
        HandleMove();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            _isGround = true;
        }
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (_isGround)
        {
            Vector3 velocity = _rigidBody.linearVelocity;
            velocity.y = 0;
            _rigidBody.linearVelocity = velocity;

            _rigidBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void HandleLook()
    {
        Vector2 lookInput = lookAction != null ? lookAction.action.ReadValue<Vector2>() : Vector2.zero;

        float yaw = lookInput.x * mouseSensitivity;
        transform.Rotate(Vector3.up * yaw);
        _pitch = Mathf.Clamp(_pitch - lookInput.y * mouseSensitivity, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);

    }

    private void HandleMove()
    {
        if (_controller.isGrounded)
        {
            _velocity.y = 0f;
        }
        Vector2 moveInput = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;


        _velocity.y += gravity * Time.deltaTime;
        float currentSpeed = moveSpeed;
        Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 finalMotion = moveDir * currentSpeed + Vector3.up * _velocity.y;
        _controller.Move(finalMotion * Time.deltaTime);
    }
}
