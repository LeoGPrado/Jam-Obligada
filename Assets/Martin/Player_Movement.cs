using Unity.VisualScripting;
using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    [SerializeField] private float speedMove;
    [SerializeField] private float jumpForce;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask whatIsGround;

    private bool isDetectable;

    private Rigidbody2D rb2D;
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Movement();
        Flip();
    }

    private void Movement()
    {
        float xInput = Input.GetAxisRaw("Horizontal");

        rb2D.linearVelocity = new Vector2(xInput * speedMove, rb2D.linearVelocity.y);
    }

    private void Flip()
    {

    }
}
