using Unity.VisualScripting;
using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    [SerializeField] private float speedMove;
    [SerializeField] private float jumpForce;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask whatIsGround;

    private bool isDetectable = true;
    private bool canMove = true;

    private Rigidbody2D rb2D;
    private SpriteRenderer sprite;

    public bool IsDetectable => isDetectable;
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        Jump();
        Hide();
        Flip();
    }
    private void FixedUpdate()
    {
        Movement();
    }

    private void Movement()
    {
        float xInput = Input.GetAxisRaw("Horizontal");

        if (canMove)
        {
            rb2D.linearVelocity = new Vector2(xInput * speedMove, rb2D.linearVelocity.y);
        }
    }

    private void Jump()
    {
        if (IsGrounded())
        {
            if (Input.GetButtonDown("Jump"))
            {
                rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, 0f);

                rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
    }

    private void Hide()
    {
        if (IsGrounded())
        {
            if(Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                isDetectable = false;
                canMove = false;

                ChangeTransparency(0.6f);

                rb2D.linearVelocity = Vector2.zero;
            }
            else
            {
                isDetectable = true;
                canMove = true;

                ChangeTransparency(1f);
            }
        }
    }

    private void ChangeTransparency(float alpha)
    {
        Color color = sprite.color;
        color.a = alpha;
        sprite.color = color;
    }

    private void Flip()
    {

    }

    private bool IsGrounded()
    {
        return Physics2D.Raycast(groundCheck.position, Vector2.down, 0.3f, whatIsGround);
    }
}
