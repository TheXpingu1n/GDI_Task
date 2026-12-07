using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // This script handles the player's movement, including forward movement, horizontal movement, and jumping.
    // It also manages the player's jump count to allow for double jumps and interacts with the Animator for jump animations.
    // The script uses a Rigidbody for physics-based movement and checks for ground contact
    // using a GroundCheck transform and a LayerMask for the ground.
    Rigidbody rb;
    [SerializeField] float forwardSpeed = 8f;
    [SerializeField] float horizontalSpeed = 6f;
    [SerializeField] float jumpForce = 6f;
    [SerializeField] Transform GroundCheck;
    [SerializeField] LayerMask ground;
    // jumpCount keeps track of the number of jumps made,
    // and maxJumps defines the maximum allowed jumps (e.g., double jump).
    int jumpCount = 0;
    int maxJumps = 2;

    Animator anim;

    void Start()
    {
        // Get the Rigidbody and Animator components attached to the player GameObject.
        // Rigidbody is used for physics-based movement, and Animator is used for handling animations.
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // If the game is paused (time scale is 0), do not process movement or jumping.
        // Check if the player is grounded and
        // reset jumpCount if they are on the ground and not moving upwards.
        if (Time.timeScale == 0f) return;
        if (IsGrounded() && rb.linearVelocity.y <= 0.1f)
        {
            jumpCount = 0;
        }

        // Handle horizontal movement based on player input.
        float horizontalInput = Input.GetAxis("Horizontal");
        // Set the player's velocity to move forward at a constant speed
        // and allow horizontal movement based on input.
        rb.linearVelocity = new Vector3(horizontalInput * horizontalSpeed, rb.linearVelocity.y, forwardSpeed);

        // Handle jumping when the jump button is pressed
        // and the player has not exceeded the maximum jump count.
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
        // Apply an upward force to the player's Rigidbody to make them jump.
        // This sets the vertical component of the velocity to the jumpForce
        // while preserving the horizontal and forward components.
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
    }

    bool IsGrounded()
    {
        // Check if the player is grounded by performing a sphere check at the GroundCheck position.
        // The sphere has a radius of 0.1 units and checks against the specified ground LayerMask.

        return Physics.CheckSphere(GroundCheck.position, 0.1f, ground);
    }
}