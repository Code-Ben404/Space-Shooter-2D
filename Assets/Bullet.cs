using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        // Move the bullet straight up
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    // Automatically destroy the bullet when it leaves the camera view to save memory
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}