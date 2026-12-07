using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLife : MonoBehaviour
{   // This script handles the player's life and death mechanics,
    // including detecting when the player falls off the map or collides with enemies.
    // It also manages the player's interactions with enemies,
    // allowing the player to kill enemies by jumping on them.
    bool dead = false;
    Rigidbody rb;

    void Start()
    {
        // Get the Rigidbody component attached to the player GameObject.
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (transform.position.y < -1f && !dead)
        {
            Die();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (dead) return;

        if (collision.gameObject.CompareTag("Enemy Head"))
        {
            KillEnemy(collision.transform.parent.gameObject);
        }
        else if (collision.gameObject.CompareTag("Enemy Body"))
        {
            // Check if the collision normal indicates that the player is above the enemy
            // If the normal's y component is greater than 0.5, it means the player is above the enemy
            // In that case, the player kills the enemy; otherwise, the player dies
            // This allows for a mechanic where the player can jump on enemies to defeat them,
            // but colliding from the side or below results in the player's death
            // The threshold of 0.5 is used to determine if the collision is primarily from above
            // This is a common approach in platformer games to differentiate between stomping on an enemy
            // and taking damage from it
            // The collision.contacts array contains information about the contact points of the collision
            // We check the first contact point's normal to determine the direction of the collision
            // This logic ensures that the player can only kill the enemy if they are coming from above,
            // adding a skill-based element to the gameplay
            // if we decrease the threshold, it would allow for more leniency in killing enemies,
            // while increasing it would require more precise jumps
            if (collision.contacts[0].normal.y > 0.45f)
            {
                KillEnemy(collision.gameObject);
            }
            else
            {
                Die();
            }
        }
    }

    void KillEnemy(GameObject enemy)
    {
        Destroy(enemy);

        if (rb != null)
        {
            // When the player kills an enemy, we give them a bounce effect by setting their vertical velocity
            // This creates a satisfying feedback loop for the player,
            // rewarding them for successful enemy kills
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 7f, rb.linearVelocity.z);
        }

        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.AddEnemyKill();
        }
    }

    void Die()
    {
        // When the player dies, we set the dead flag to true to prevent further interactions
        // We also disable the MeshRenderer to make the player invisible and set the Rigidbody to kinematic
        // This stops the player from being affected by physics, effectively freezing them in place
        // We also disable the PlayerMovement script to prevent any further input or movement
        // Finally, we trigger the game over sequence in the GameUIManager to handle end-of-game logic
        dead = true;

        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null) mr.enabled = false;

        if (rb != null) rb.isKinematic = true;

        PlayerMovement pm = GetComponent<PlayerMovement>();
        if (pm != null) pm.enabled = false;

        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.TriggerGameOver();
        }
    }
}
