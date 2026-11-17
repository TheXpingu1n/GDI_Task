using UnityEngine;

public class stickyPlatform : MonoBehaviour
{
    // Start is called before the first frame update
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
