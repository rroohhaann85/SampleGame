using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private float moveInput = 0f;

    private float screenHalfWidth;
    private float playerHalfWidth;

    private enum MoveState { Idle, Running }
    private MoveState lastMoveState = MoveState.Idle;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Vector2 screenBounds = Camera.main.ScreenToWorldPoint(
            new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z)
        );
        screenHalfWidth = screenBounds.x;
        playerHalfWidth = spriteRenderer.bounds.extents.x;
    }

    void Update()
    {
        float keyboardMove = Input.GetAxis("Horizontal");
        float finalMove = keyboardMove + moveInput;

        // Move the player
        rb.linearVelocity = new Vector2(finalMove * speed, rb.linearVelocity.y);

        // Flip sprite
        if (finalMove > 0) spriteRenderer.flipX = false;
        else if (finalMove < 0) spriteRenderer.flipX = true;

        ClampPosition();

        // === Trigger animations only on state change ===
        if (finalMove != 0 && lastMoveState != MoveState.Running)
        {
            animator.SetTrigger("run");
            lastMoveState = MoveState.Running;
        }
        else if (finalMove == 0 && lastMoveState != MoveState.Idle && isGrounded)
        {
            animator.SetTrigger("idle");
            lastMoveState = MoveState.Idle;
        }

        // Jump (keyboard)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }

    public void MoveLeft()
    {
        moveInput = -1;
        if (lastMoveState != MoveState.Running)
        {
            animator.SetTrigger("run");
            lastMoveState = MoveState.Running;
        }
    }

    public void MoveRight()
    {
        moveInput = 1;
        if (lastMoveState != MoveState.Running)
        {
            animator.SetTrigger("run");
            lastMoveState = MoveState.Running;
        }
    }

    public void StopMove()
    {
        moveInput = 0;
        if (lastMoveState != MoveState.Idle && isGrounded)
        {
            animator.SetTrigger("idle");
            lastMoveState = MoveState.Idle;
        }
    }

    public void Jump()
    {
        if (isGrounded)
        {
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            animator.SetTrigger("jump");
        }
    }

    private void ClampPosition()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -screenHalfWidth + playerHalfWidth, screenHalfWidth - playerHalfWidth);
        transform.position = pos;
    }

    // Ground check
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            // If stopped on ground, ensure idle trigger fires
            if (moveInput == 0 && lastMoveState != MoveState.Idle)
            {
                animator.SetTrigger("idle");
                lastMoveState = MoveState.Idle;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}
