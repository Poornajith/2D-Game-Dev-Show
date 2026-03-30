using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class MovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float groundCheckDistance = 1f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundChecker;

    [Header("Effects")]
    [SerializeField] private ParticleSystem dustParticles;
    [SerializeField] private ParticleSystem dustBurstParticles;

    private Rigidbody rb;
    private Animator animator;
    private Vector2 moveInput;
    private bool isFacingRight = true;
    private bool wasGrounded;

    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int speedHash = Animator.StringToHash("speed");
    private static readonly int groundedHash = Animator.StringToHash("isGrounded");

    private InputAction moveAction;
    private InputAction jumpAction;
    private PlayerInput playerInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        playerInput = GetComponent<PlayerInput>();
    }

    void OnEnable()
    {
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];

        jumpAction.performed += OnJumpPerformed;
    }
    void OnDisable()
    {
        jumpAction.performed -= OnJumpPerformed;
    }
    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        if (CheckGrounded())
        {
            // Use ForceMode.Impulse for immediate snap
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger(JumpHash);
        }
    }

    void FixedUpdate()
    {
        ApplyMovement();

        bool isGrounded = CheckGrounded();

        // Just Landed!
        if (isGrounded && !wasGrounded)
        {
            dustBurstParticles.Play();
        }

        wasGrounded = isGrounded;
        float horizontalSpeed = Mathf.Abs(rb.linearVelocity.x);

        // Play dust if moving fast on the ground
        if (isGrounded && horizontalSpeed > 0.1f)
        {
            if (!dustParticles.isPlaying) dustParticles.Play();
        }
        else
        {
            if (dustParticles.isPlaying) dustParticles.Stop();
        }

        // Tell the animator if we are on the ground or in the air
        animator.SetBool("isGrounded", CheckGrounded());

        // Use Abs so speed is always positive for the animator
        animator.SetFloat(speedHash, horizontalSpeed);
    }
    private void ApplyMovement()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        // IMPORTANT: Only modify X, keep current Y velocity for gravity/jumping
        float targetXVelocity = moveInput.x * walkSpeed;
        rb.linearVelocity = new Vector3(targetXVelocity, rb.linearVelocity.y, 0);

        // Flip Logic
        if (moveInput.x > 0 && !isFacingRight) Flip();
        else if (moveInput.x < 0 && isFacingRight) Flip();
    }
    private void Flip()
    {
        isFacingRight = !isFacingRight;
        // Rotation is cleaner for 2.5D characters than scaling -1
        transform.Rotate(0, 180, 0);
    }
    private bool CheckGrounded()
    {
        // Draw a visual ray in the editor to debug
        Debug.DrawRay(groundChecker.position, Vector3.down * groundCheckDistance, Color.red);
        return Physics.Raycast(groundChecker.position, Vector3.down, groundCheckDistance, groundLayer);
    }
}
