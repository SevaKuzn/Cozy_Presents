using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private CharacterController _controller;
    private Vector3 _velocity;
    private float _pitch;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        moveAction?.action.Enable();
        lookAction?.action.Enable();
    }

    private void OnDisable()
    {
        moveAction?.action.Disable();
        lookAction?.action.Disable();
    }

    private void Update()
    {
        HandleLook();
        HandleMove();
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
        if (_controller.isGrounded && _velocity.y < 0f)
            _velocity.y = -2f;

        Vector2 moveInput = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

        float currentSpeed = moveSpeed;
        Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;

        _velocity.y += gravity * Time.deltaTime;

        Vector3 finalMotion = moveDir * currentSpeed + Vector3.up * _velocity.y;
        _controller.Move(finalMotion * Time.deltaTime);
    }
}
