using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float forwardSpeed = 8f;
    [SerializeField] float horizontalSpeed = 6f;
    [SerializeField] float jumpForce = 6f;
    [SerializeField] Transform GroundCheck;
    [SerializeField] LayerMask ground;

    int jumpCount = 0;
    int maxJumps = 2;

    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (IsGrounded() && rb.linearVelocity.y <= 0.1f)
        {
            jumpCount = 0;
        }

        
        float horizontalInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector3(horizontalInput * horizontalSpeed, rb.linearVelocity.y, forwardSpeed);

      
        if (Input.GetButtonDown("Jump") && jumpCount < maxJumps)
        {
            jump();
            if (AudioManager.instance != null) AudioManager.instance.PlayJump();
            if (anim != null)
            {
                anim.Play("Jump", 0, 0f);
            }
            jumpCount++;
        }
    }

    void jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
    }

    bool IsGrounded()
    {
        return Physics.CheckSphere(GroundCheck.position, 0.1f, ground);
    }
}