using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem; // Needed for InputAction

public class Player : MonoBehaviour
{
    public int coins;
    public int health = 100;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public Image HealthImage;

    private Rigidbody2D rb;
    private bool isGrounded;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerInputActions inputActions;

    public int extraJumpValue = 1;
    private int extraJumps;

    // Input Actions
    
void Awake() 
{ 
    rb = GetComponent<Rigidbody2D>(); inputActions = new PlayerInputActions(); 
}
 void OnEnable() 
 { 
    inputActions.Enable();
  }
  void OnDisable() 
  { 
    inputActions.Disable();
   }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        extraJumps = extraJumpValue;
    }

  void Update()
{
    Debug.Log("Grounded: " + isGrounded);

    // Read movement input
Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>(); 
rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
 if (inputActions.Player.Jump.triggered && isGrounded) 
 { 
    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); 
 }

    // Jump
    if (inputActions.Player.Jump.triggered)
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        else if (extraJumps > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            extraJumps--;
        }
    }

    SetAnimation(moveInput.x);
}

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer); 
        if (isGrounded) 
        { 
            extraJumps = extraJumpValue;
        }
    }

    private void SetAnimation(float moveInput)
    {
        if (isGrounded)
        {
            if (moveInput == 0)
                animator.Play("Player_Idle");
            else
                animator.Play("Player_Run");
        }
        else
        {
            if (rb.linearVelocity.y > 0)
                animator.Play("Player_Jump");
            else
                animator.Play("Player_Fall");
        }
    }

private void OnCollisionEnter2D(Collision2D collision)
{
    Debug.Log("Collided with: " + collision.gameObject.name);
    if (collision.gameObject.CompareTag("Damage"))
    {
        Debug.Log("Hazard detected!");
        health -= 25;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        StartCoroutine(BlinkRed());

        if (health <= 0)
        {
            Die();
        }
    }
}


    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}
