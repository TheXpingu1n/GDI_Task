using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLife : MonoBehaviour
{
    bool dead = false;
    Rigidbody rb;

    void Start()
    {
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
            if (collision.contacts[0].normal.y > 0.5f)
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
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 7f, rb.linearVelocity.z);
        }

        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.AddEnemyKill();
        }
    }

    void Die()
    {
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
