using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;
    public Transform ceilingCheck;
    public Transform GroundCheck;
    public LayerMask groundObjects;

    private Rigidbody2D rb;
    private bool facingRight = true;
    private float moveDirection;
    private bool isJumping = false;

    // Awake is called after all objects are initialized. Called in a random order.
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); // Will look for a componet on this GameObject ( what the script is attached to) of type Rigidbody2D

    }

    // Update is called once per frame
    void Update()
    {
        // Get Input
        ProcessInputs(); 

        // Animate
        Animate();

    }

    // Better for hanuling Physics, can be called multiple times per update frame.
    private void FixedUpdate()
    {
        // Move
        Move();
    }

    private void Animate()
    {
        // Animate
        if (moveDirection > 0 && !facingRight)
        {
            Flipcharacter();
        }
        else if (moveDirection < 0 && facingRight)
        {
            Flipcharacter();
        } 
    }


    private void Move()
    {
        rb.velocity = new Vector2(moveDirection * moveSpeed, rb.velocity.y);
        if(isJumping)
        {
            rb.AddForce(new Vector2(0f, jumpForce));
        }
        isJumping = false;       
    }


    private void ProcessInputs()
    {
        moveDirection = Input.GetAxis("Horizontal"); // Scale of -1 -> 1
        if(Input.GetButtonDown("Jump"))
        {
            isJumping = true;
        }
    }

    private void Flipcharacter()
    {
        
        facingRight = !facingRight; // Inverse bool
        transform.Rotate(0f, 180f, 0f);
    }
}
