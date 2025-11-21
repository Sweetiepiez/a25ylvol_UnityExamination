using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(CapsuleCollider2D))]
public class PlatformerMovement : MonoBehaviour
{
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float gravityMultiplier = 1;
    private SpriteRenderer spriteRenderer;

    public bool controlEnabled { get; set; } = true; // Editable from Unity Events
    public UnityEvent onAction2;

    private Vector2 moveInput;
    private Rigidbody2D rb;

    // Platformer specific variables
    private CircleCollider2D groundCheckCollider;
    private LayerMask groundLayer = ~0;
    private Vector2 velocity;
    private bool jumpInput;
    private bool jumpReleased;
    private bool wasGrounded;
    private bool isGrounded;

    [Header("Optional Components")]
    [SerializeField] private Animator animator;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        groundCheckCollider = GetComponent<CircleCollider2D>();
        groundCheckCollider.isTrigger = true;

        // Set gravity scale to 0 so player won't "fall" 
        rb.gravityScale = 0;
    }

    void Update()
    {
        velocity = TranslateInputToVelocity(moveInput);

        if (animator != null)
        {
            animator.SetFloat("velocityX", rb.linearVelocity.x);
            animator.SetFloat("velocityY", rb.linearVelocity.y);
        }

        // Apply jump-input:
        if (jumpInput && wasGrounded)
        {
            velocity.y = jumpForce;
            jumpInput = false;
        }

        // Ground contact checks
        if (wasGrounded && !isGrounded)
        {
            if (velocity.y < 0)
            {
                // Has fallen
            }
            else
            {
                // Has jumped
            }
        }
        else if (!wasGrounded && isGrounded)
        {
            jumpReleased = false;
        }
        wasGrounded = isGrounded;

        // Flip sprite according to direction (if a sprite renderer has been assigned)
        if (spriteRenderer)
        {
            if (moveInput.x > 0.01f)
                spriteRenderer.flipX = false;
            else if (moveInput.x < -0.01f)
                spriteRenderer.flipX = true;
        }
    }

    private void FixedUpdate()
    {
        isGrounded = IsGrounded();
        ApplyGravity();
        rb.linearVelocity = velocity;

        if (animator != null)
        {
            animator.SetBool("grounded", isGrounded);
            animator.SetFloat("speedY", velocity.y);
            animator.SetFloat("speedX", velocity.x);
        }
    }

    private bool IsGrounded()
    {
        return groundCheckCollider.IsTouchingLayers(groundLayer);
    }

    private void ApplyGravity()
    {
        if (isGrounded && velocity.y < 0.0f)
        {
            velocity.y = -1.0f;
        }
        else
        {
            if (velocity.y > 0)
            {
                float deceleration = jumpReleased ? 30 : 7;
                velocity.y += Physics2D.gravity.y * deceleration * Time.deltaTime;
            }
            else
            {
                velocity.y += Physics2D.gravity.y * gravityMultiplier * Time.deltaTime;
            }
        }
    }

    Vector2 TranslateInputToVelocity(Vector2 input)
    {
        return new Vector2(input.x * maxSpeed, velocity.y);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = controlEnabled ? context.ReadValue<Vector2>().normalized : Vector2.zero;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started && controlEnabled)
        {
            jumpInput = true;
            jumpReleased = false;
        }

        if (context.canceled && controlEnabled)
        {
            jumpReleased = true;
            jumpInput = false;
        }
    }

    public void Action2(InputAction.CallbackContext context)
    {
        if (context.started && controlEnabled)
        {
            Debug.Log("Action2!");
            onAction2.Invoke();
            if (animator != null)
                animator.SetTrigger("_attack");
        }
    }
}
