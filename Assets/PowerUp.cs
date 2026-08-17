using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { WeaponUpgrade, OverchargeLaser, EnergyShield }
    
    [Header("Settings")]
    public PowerUpType type;
    public float speed = 2f;
    public float laserDuration = 5f; 

    [Header("Magnet Settings")]
    public float magnetRadius = 6f;
    public float magnetSpeed = 8f;  

    private Transform playerTransform;

    void Start()
    {
        // Automatically find the player ship when the loot drops
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            // Route the logic based on what type of power-up this is
            switch (type)
            {
                case PowerUpType.WeaponUpgrade:
                    player.UpgradeWeapon();
                    break;
                case PowerUpType.OverchargeLaser:
                    player.ActivateSecondaryLaser(laserDuration);
                    break;
                case PowerUpType.EnergyShield:
                    player.ActivateShield();
                    break;
            }
            
            // --- NEW: Play the power-up sound! ---
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayPowerUp();
            }
            
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (playerTransform == null || !playerTransform.gameObject.activeInHierarchy)
        {
            NormalMovement();
            return;
        }

        // 2. Measure the exact distance between the loot and the ship
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        // 3. If the ship is inside the radius, activate the magnet!
        if (distanceToPlayer <= magnetRadius)
        {
            transform.position = Vector3.MoveTowards(transform.position, playerTransform.position, magnetSpeed * Time.deltaTime);
        }
        else
        {
            NormalMovement(); 
        }
    }

    private void NormalMovement()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }
}