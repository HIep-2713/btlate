using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonPlayer : MonoBehaviour
{
    public float move;
    public float speed;
    public Animator ani;
    public Rigidbody2D rb;
    public bool Isfacing = true;
    public Vector3 theScale;
    public float jumpForce = 5f;
    private bool isDead = false;
    public Transform firePoint;
    private int jumpCount = 0;
    private bool isGrounded;
    private bool isCrouching = false;

   
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
    }

    void Update()
    {
        // Di chuy?n trái ph?i b?ng A/D
        if (Input.GetKey(KeyCode.A))
            move = -1f;
        else if (Input.GetKey(KeyCode.D))
            move = 1f;
        else
            move = 0f;

        rb.velocity = new Vector2(move * speed, rb.velocity.y);

        // Flip nhân v?t
        if (move > 0 && !Isfacing)
            Flip();
        else if (move < 0 && Isfacing)
            Flip();

        ani.SetFloat("move", Mathf.Abs(move));

        // T? h?p phím W + J = JumpAttack
        if (Input.GetKeyDown(KeyCode.W) && Input.GetKey(KeyCode.J) && jumpCount < 2)
        {
            jumpCount++;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            ani.SetTrigger("JumpAttack");
        }
        // Nh?y bình th??ng n?u ch? nh?n W
        else if (Input.GetKeyDown(KeyCode.W) && jumpCount < 2)
        {
            jumpCount++;
            if (jumpCount == 1)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                ani.SetTrigger("Jump");
            }
            else if (jumpCount == 2)
            {
                rb.velocity = new Vector2(transform.localScale.x * 5f, jumpForce);
                ani.SetTrigger("FlyKick");
            }
        }

        // Cúi ng??i
        if (Input.GetKey(KeyCode.S))
        {
            ani.SetBool("Crouch", true);
            isCrouching = true;
        }
        else
        {
            ani.SetBool("Crouch", false);
            isCrouching = false;
        }

        // T?n công th??ng b?ng J (ch? khi KHÔNG nh?n W)
        if (Input.GetKeyDown(KeyCode.J) && !Input.GetKey(KeyCode.W))
        {

            ani.SetTrigger("Attack");
        }
        
    }

    private void Flip()
    {
        Isfacing = !Isfacing;
        theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0; // Reset l?i khi ch?m ??t
            isGrounded = true;
        }
    }

    void Disappear()
    {
        gameObject.SetActive(false);
    }

   
    

    void Die()
    {
        isDead = true;
        ani.SetTrigger("Die");
        GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        this.enabled = false; // t?t script ?i?u khi?n
    }
    
}
