using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    [SerializeField] float speed = 2.5f;
    [SerializeField] float lookAhead = 0.6f;
    [SerializeField] LayerMask groundLayer;

    int direction = 1;

    void Start()
    {
        if (Random.value > 0.5f) direction = -1;
        UpdateFacingDirection();
    }


    public void SetTileBounds(float tileMinX, float tileMaxX) { }

    void Update()
    {
        if (Time.timeScale == 0f || speed <= 0f) return;


        Vector3 rayOrigin = transform.position + (Vector3.right * direction * lookAhead) + (Vector3.up * 0.5f);

   
        if (!Physics.Raycast(rayOrigin, Vector3.down, 2.5f, groundLayer))
        {
            direction *= -1;
            UpdateFacingDirection();
            return;
        }

        transform.Translate(Vector3.right * direction * speed * Time.deltaTime, Space.World);
    }

    void UpdateFacingDirection()
    {
        if (transform.childCount > 0)
        {
            Transform model = transform.GetChild(0);
            if (model.GetComponent<Animator>() != null)
            {
                model.rotation = Quaternion.Euler(0f, direction == 1 ? 90f : -90f, 0f);
            }
        }
    }
}
