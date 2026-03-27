using Unity.VisualScripting;
using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    [SerializeField] private float speedMove;
    [SerializeField] private float jumpForce;
    [SerializeField] private GameObject model;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask whatIsGround;

    private bool isDetectable = true;
    public bool canMove = true;
    private bool facingRight = true;
    private bool isJumping = false;



    private Rigidbody2D rb2D;
    private SpriteRenderer sprite;
    private Animator anim;

    public bool IsDetectable => isDetectable;
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        anim.SetBool("isGrounded", IsGrounded());

        if (IsGrounded() && isJumping)
            isJumping = false;

        Jump();
        Hide();

    }
    private void FixedUpdate()
    {
        Movement();
    }

    private void Movement()
    {
        float xInput = Input.GetAxisRaw("Horizontal");

        Flip(xInput);

        if (canMove)
        {
            rb2D.linearVelocity = new Vector2(xInput * speedMove, rb2D.linearVelocity.y);
        }

        if(Mathf.Abs(rb2D.linearVelocityX) > 0.1f)
        {
            anim.SetBool("isWalking", true);
        }
        else
        {
            anim.SetBool("isWalking", false);
        }
    }

    private void Jump()
    {
        if (IsGrounded() && Input.GetButtonDown("Jump"))
        {
            isJumping = true;
            anim.SetTrigger("jump");
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, 0f);
            rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void Hide()
    {
        if (IsGrounded())
        {
            if(Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                anim.SetBool("isCrouching", true);

                isDetectable = false;
                canMove = false;

                ChangeTransparency(0.6f);

                rb2D.linearVelocity = Vector2.zero;
            }
            else
            {
                anim.SetBool("isCrouching", false);
                anim.SetTrigger("standUp");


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

    private void Flip(float xInput)
    {
        if (xInput > 0 && !facingRight)
        {
            model.transform.localScale = new Vector3(1, transform.localScale.y, transform.localScale.z);
            facingRight = true;
        }
        else if (xInput < 0 && facingRight)
        {
            model.transform.localScale = new Vector3(-1, transform.localScale.y, transform.localScale.z);
            facingRight = false;
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.Raycast(groundCheck.position, Vector2.down, 0.1f, whatIsGround);
    }
}
