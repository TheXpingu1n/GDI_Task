using UnityEngine;

public class stickyPlatform : MonoBehaviour
{
    //  this script is attached to a platform that the player can stick to when they collide with it.
    //  when the player collides with the platform, they will become a child of the platform and move with it.
    //  when the player exits the collision, they will no longer be a child of the platform and will move independently.
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "player")
            collision.gameObject.transform.SetParent(transform);
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.name == "player")
            collision.gameObject.transform.SetParent(null);
    }
}
