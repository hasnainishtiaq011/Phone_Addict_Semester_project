
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class RayyanMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 2f;
    public float runSpeed = 4f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;
    public float rotationSpeed = 12f;

    [Header("Camera")]
    public Transform cameraTransform;

    private CharacterController controller;
    private Animator animator;
    private float verticalVelocity;

    void Start()
    {
        // Get required components
        controller = GetComponent<CharacterController>();

        // Animator may be on Rayyan or a child object
// Animator is attached directly to Rayyan
animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogWarning(
                "Animator not found on Rayyan or its children!"
            );
        }

        if (cameraTransform == null)
        {
            Debug.LogWarning(
                "Camera Transform is not assigned in the Inspector!"
            );
        }
    }

    void Update()
    {
        // WASD and Arrow Keys
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 inputDirection = new Vector3(
            horizontal,
            0f,
            vertical
        ).normalized;

        // Camera-relative movement
        Vector3 moveDirection = inputDirection;

        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            moveDirection = (
                forward * vertical +
                right * horizontal
            ).normalized;
        }

        // Walking and running
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        float currentSpeed = isRunning
            ? runSpeed
            : walkSpeed;

        // Rotate Rayyan toward movement direction
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Ground detection and gravity
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Jump
        if (
            controller.isGrounded &&
            Input.GetKeyDown(KeyCode.Space)
        )
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }

        // Apply gravity
        verticalVelocity += gravity * Time.deltaTime;

        // Calculate movement
        Vector3 movement = moveDirection * currentSpeed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);

        // Update animations
        if (animator != null)
        {
            float animationSpeed =
                inputDirection.magnitude * currentSpeed;

            animator.SetFloat("Speed", animationSpeed);
        }
    }
}
