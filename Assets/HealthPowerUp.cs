using UnityEngine;

public class HealthPowerUp : MonoBehaviour
{
    [Header("Settings")]
    public float fallSpeed = 2f;
    
    // Optional: Add a sound effect clip here later!
    // public AudioClip healSound; 

    void Update()
    {
        // Slowly fall down the screen
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // We use PlayerController because that is the exact name of your class!
            PlayerController playerScript = other.GetComponent<PlayerController>();
            
            if (playerScript != null)
            {
                playerScript.RestoreFullHealth();
            }
            
            Destroy(gameObject);
        }
    }

    // Clean up if the player misses it and it falls off screen
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}