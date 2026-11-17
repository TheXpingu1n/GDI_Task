using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileMover : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    [SerializeField] float moveRange = 2.5f;

    float startX;
    int direction = 1;

    void Start()
    {
        startX = transform.position.x;
        if (Random.value > 0.5f) direction = -1;
    }

    void Update()
    {
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        if (transform.position.x >= startX + moveRange)
            direction = -1;
        else if (transform.position.x <= startX - moveRange)
            direction = 1;
    }
}