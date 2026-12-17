using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private CharacterController _controller;
    [SerializeField] public AudioSource actionSound;
    [SerializeField] public AudioSource openCloseSound;

    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;

    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference interactAction;

    [SerializeField] private float interactDistance = 2.5f;
    [SerializeField] private LayerMask interactLayer = ~0;
    [SerializeField] private float holdThreshold = 0.3f;

    [SerializeField] private Transform handPoint;
    [SerializeField] private Vector3 heldItemOffset = Vector3.zero;
    [SerializeField] private Vector3 heldItemRotation = Vector3.zero;

    private Vector3 _velocity;
    private float _pitch;

    private IInteractable _currentTarget;
    private GameObject _heldItem;

    private Vector3 _originalScale = Vector3.one;
    private Quaternion _originalRotation = Quaternion.identity;

    private float _pressStartTime = -1f;
    private bool _isHolding = false;
    private bool _holdActionTriggered = false;

    public bool IsHoldingSomething => _heldItem != null;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        moveAction?.action.Enable();
        lookAction?.action.Enable();
        interactAction?.action.Enable();
        interactAction.action.started += OnInteractStarted;
        interactAction.action.canceled += OnInteractCanceled;
    }

    private void OnDisable()
    {
        moveAction?.action.Disable();
        lookAction?.action.Disable();
        interactAction.action.started -= OnInteractStarted;
        interactAction.action.canceled -= OnInteractCanceled;
        interactAction.action.Disable();
    }

    private void Update()
    {
        HandleLook();
        HandleMove();
        HandleInteractionRaycast();
        HandleHoldPickup();
        UpdateHeldItem();
    }

    private void HandleLook()
    {
        Vector2 lookInput = lookAction != null ? lookAction.action.ReadValue<Vector2>() : Vector2.zero;
        transform.Rotate(Vector3.up * lookInput.x * mouseSensitivity);
        _pitch = Mathf.Clamp(_pitch - lookInput.y * mouseSensitivity, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }

    private void HandleMove()
    {
        if (_controller.isGrounded && _velocity.y < 0f)
        {
            _velocity.y = -2f;
        }

        Vector2 moveInput = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
        Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;

        _velocity.y += gravity * Time.deltaTime;
        _controller.Move((moveDir * moveSpeed + Vector3.up * _velocity.y) * Time.deltaTime);
    }

    private void HandleInteractionRaycast()
    {
        Ray ray = new Ray(cameraPivot.position, cameraPivot.forward);
        IInteractable newTarget = null;

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer))
        {
            if (hit.collider.gameObject != _heldItem)
            {
                newTarget = FindInteractable(hit.collider);
            }
        }

        _currentTarget = newTarget;
    }

    private IInteractable FindInteractable(Collider collider)
    {
        if (collider.TryGetComponent<IInteractable>(out var direct))
        {
            return direct;
        }
        Transform t = collider.transform.parent;
        while (t != null)
        {
            if (t.TryGetComponent<IInteractable>(out var parent))
            {
                return parent;
            }
            t = t.parent;
        }
        return null;
    }

    private void HandleHoldPickup()
    {
        if (_isHolding && !_holdActionTriggered && Time.time - _pressStartTime >= holdThreshold)
        {
            _holdActionTriggered = true;

            if (_heldItem != null)
            {
                Drop();
            }
            else if (_currentTarget != null)
            {
                _currentTarget.TryPickUp(this);
            }   
        }
    }

    private void OnInteractStarted(InputAction.CallbackContext ctx)
    {
        _pressStartTime = Time.time;
        _isHolding = true;
        _holdActionTriggered = false;
    }

    private void OnInteractCanceled(InputAction.CallbackContext ctx)
    {
        float holdDuration = Time.time - _pressStartTime;
        _isHolding = false;

        if (!_holdActionTriggered && holdDuration < holdThreshold)
        {
            if (_currentTarget != null && _currentTarget.ShortInteract(this))
            {
                
            }
            else if (_heldItem != null)
            {
                Drop();
            }
        }
        _pressStartTime = -1f;
    }
    private void UpdateHeldItem()
    {
        if (_heldItem == null) return;
        Vector3 basePos = handPoint != null ? handPoint.position : cameraPivot.position;
        Quaternion baseRot = handPoint != null ? handPoint.rotation : cameraPivot.rotation;


        _heldItem.transform.position = basePos + handPoint.TransformVector(heldItemOffset);
        _heldItem.transform.rotation = baseRot * Quaternion.Euler(heldItemRotation);
    }


    public bool PickUp(GameObject item)
    {
        _originalScale = item.transform.localScale;
        _originalRotation = item.transform.rotation;

        _heldItem = item;

        var col = item.GetComponent<Collider>();
        col.enabled = false;

        var rb = item.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        actionSound.Play();
        return true;
    }

    public void Drop()
    {
        Vector3 dropPos = cameraPivot.position + cameraPivot.forward * 1.5f;

        if (Physics.Raycast(dropPos + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 10f))
        {
            dropPos.y = hit.point.y + 0.5f;
        }   
        else
        {
            dropPos.y = cameraPivot.position.y - 1f;
        }

        _heldItem.transform.position = dropPos;
        _heldItem.transform.rotation = Quaternion.identity;
        _heldItem.transform.localScale = _originalScale;
        var col = _heldItem.GetComponent<Collider>();
        col.enabled = true;
        var rb = _heldItem.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;

        actionSound.Play();
        _heldItem = null;
    }

    public GameObject GetHeldItem() => _heldItem;

    public void ClearHands()
    {
        if (_heldItem != null)
        {
            actionSound.Play();
            _heldItem = null;
        }
    }
}