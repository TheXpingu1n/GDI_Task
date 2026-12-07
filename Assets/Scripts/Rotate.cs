using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    // Speed of rotation in degrees per second

    [SerializeField] float SpeedX = 0f;
    [SerializeField] float SpeedY = 0.5f;
    [SerializeField] float SpeedZ = 0f;
    // Update is called once per frame
    // Rotate the object around its local axes based on the specified speeds
    // The rotation is applied in degrees per second, so we multiply by Time.deltaTime to make it frame rate independent
    // The rotation is applied in the order of X, Y, Z axes
    void Update()
    {
        transform.Rotate(360 * SpeedX * Time.deltaTime, 360 * SpeedY * Time.deltaTime, 360 * SpeedZ * Time.deltaTime);
    }
}
