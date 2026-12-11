using UnityEngine;

/// <summary>
/// Minimal first-person controller foundation.
/// Connect a mobile UI joystick to SetMoveInput and a look pad to AddLookDelta.
/// A CharacterController component is required on this GameObject.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class MobileFPSController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraPivot;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 3.2f;
    [SerializeField, Min(0f)] private float gravity = -18f;

    [Header("Look")]
    [SerializeField, Min(0f)] private float lookSensitivity = 0.12f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private CharacterController characterController;
    private Vector2 moveInput;
    private Vector2 pendingLook;
    private float verticalVelocity;
    private float pitch;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (cameraPivot == null)
        {
            Debug.LogError("MobileFPSController: Assign the camera pivot in the Inspector.", this);
            enabled = false;
        }
    }

    /// <summary>Call from the on-screen movement joystick. Values should be clamped to -1..1.</summary>
    public void SetMoveInput(Vector2 value)
    {
        moveInput = Vector2.ClampMagnitude(value, 1f);
    }

    /// <summary>Call from a drag/look pad with the frame's touch delta.</summary>
    public void AddLookDelta(Vector2 delta)
    {
        pendingLook += delta;
    }

    private void Update()
    {
        UpdateLook();
        UpdateMovement();
    }

    private void UpdateLook()
    {
        Vector2 look = pendingLook;
        pendingLook = Vector2.zero;

        transform.Rotate(Vector3.up, look.x * lookSensitivity, Space.Self);
        pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void UpdateMovement()
    {
        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        direction = Vector3.ClampMagnitude(direction, 1f);

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = direction * moveSpeed;
        velocity.y = verticalVelocity;

        characterController.Move(velocity * Time.deltaTime);
    }

    public void SetLookSensitivity(float value)
    {
        lookSensitivity = Mathf.Clamp(value, 0.01f, 1f);
    }

    private void OnDisable()
    {
        moveInput = Vector2.zero;
        pendingLook = Vector2.zero;
    }
}
