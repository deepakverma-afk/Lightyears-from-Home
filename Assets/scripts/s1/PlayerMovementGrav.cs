
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementGrav : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float acceleration = 3f;
    public float gravity = -9.81f;

    [Header("Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 0.08f;
    public float cameraSmoothness = 12f;

    private CharacterController controller;
    private Vector3 currentVelocity;
    private Vector3 smoothVelocity;
    private float verticalVelocity;

    private float targetX;
    private float targetY;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMovement();
        HandleCamera();
    }

    void HandleMovement()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1;
            if (Keyboard.current.sKey.isPressed) input.y -= 1;
            if (Keyboard.current.aKey.isPressed) input.x -= 1;
            if (Keyboard.current.dKey.isPressed) input.x += 1;
        }

        input = Vector2.ClampMagnitude(input, 1f);
        // use cam movt
        Vector3 forward = playerCamera.forward;
        Vector3 right = playerCamera.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 targetVelocity =
            (forward * input.y + right * input.x) * moveSpeed;

        currentVelocity = Vector3.SmoothDamp(
            currentVelocity,
            targetVelocity,
            ref smoothVelocity,
            1f / acceleration
        );

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement = currentVelocity;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }

    void HandleCamera()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        targetY += mouseDelta.x * mouseSensitivity;
        targetX -= mouseDelta.y * mouseSensitivity;

        targetX = Mathf.Clamp(targetX, -85f, 85f);

        Quaternion targetRotation =
            Quaternion.Euler(targetX, targetY, 0);

        playerCamera.localRotation = Quaternion.Slerp(
            playerCamera.localRotation,
            targetRotation,
            cameraSmoothness * Time.deltaTime
        );

        transform.rotation = Quaternion.Euler(0, targetY, 0);
    }
}
