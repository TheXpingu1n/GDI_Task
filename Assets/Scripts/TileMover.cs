using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileMover : MonoBehaviour
{
    // This script moves the tile left and right within a specified range.
    // The speed and move range can be adjusted in the inspector.
    // The tile will start moving in a random direction when the game starts.

    [SerializeField] float speed = 2f;
    [SerializeField] float moveRange = 2.5f;

    float startX;
    int direction = 1;

    void Start()
    {
        startX = transform.position.x;
        // to make a tile move in random direction at the start
        if (Random.value > 0.5f) direction = -1;
    }

    void Update()
    {
        // Move the tile left and right
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);
        // Check if the tile has reached the move range and reverse direction if necessary
        if (transform.position.x >= startX + moveRange)
            direction = -1;
        else if (transform.position.x <= startX - moveRange)
            direction = 1;
    }
}