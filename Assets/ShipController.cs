using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 7f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    [Header("Effects")]
    public GameObject explosionPrefab;

    [Header("Power-Up Timers")]
    private Coroutine laserCoroutine;
    private Coroutine weaponCoroutine;

    [Header("Stats")]
    public int shieldPoints = 0;
    public int maxHealth = 5;
    public int health = 5;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.2f;
    private float nextFireTime = 0f;
    public int weaponLevel = 1; 

    [Header("Secondary Systems")]
    public GameObject laserBeam; 
    public GameObject shieldVisual; 

    [Header("Damage Timers")]
    private float laserDamageTimer = 0f;
    public float laserDamageRate = 0.5f; 

    private float laserTimer = 0f;
    private bool hasShield = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
    }

    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            if (GameManager.Instance != null && GameManager.Instance.bombCount > 0)
            {
                GameManager.Instance.bombCount--;
                DetonateSmartBomb();
            }
        }
    }

    private void DetonateSmartBomb()
    {
        Debug.Log("BOOOOOOM! Screen Cleared.");

        // HEAVY CAMERA SHAKE: Explosive rumble for Smart Bomb wipes
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.TriggerShake(0.5f, 0.4f);
        }

        GameObject[] activeBullets = GameObject.FindGameObjectsWithTag("EnemyBullet");
        foreach (GameObject bullet in activeBullets)
        {
            Destroy(bullet);
        }

        GameObject[] activeEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemyObj in activeEnemies)
        {
            Enemy enemyScript = enemyObj.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(18); 
            }
        }
        if (GameManager.Instance.bombEffectPrefab != null)
        {
            Instantiate(GameManager.Instance.bombEffectPrefab, Vector3.zero, Quaternion.identity);
        }
        GameManager.Instance.UpdateBombUI();

    }

    public void ActivateSecondaryLaser(float duration)
    {
        laserBeam.SetActive(true);
        Debug.Log("Overcharge Laser Activated!");
        
        if (laserCoroutine != null)
        {
            StopCoroutine(laserCoroutine);
        }

        laserCoroutine = StartCoroutine(LaserPowerDownRoutine(duration));
    }

    private System.Collections.IEnumerator LaserPowerDownRoutine(float duration)
    {
        yield return new WaitForSeconds(duration); 
        laserBeam.SetActive(false); 
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * speed;
    }

    public void UpgradeWeapon()
    {
        if (weaponLevel < 3) 
        {
            weaponLevel++;
            Debug.Log("Weapon Upgraded to Level: " + weaponLevel);
        }

        if (weaponCoroutine != null)
        {
            StopCoroutine(weaponCoroutine);
        }

        weaponCoroutine = StartCoroutine(WeaponPowerDownRoutine());
    }

    private System.Collections.IEnumerator WeaponPowerDownRoutine()
    {
        yield return new WaitForSeconds(15f); 
        weaponLevel = 1; 
    }

    void Shoot()
    {
        if (weaponLevel == 1)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
        else if (weaponLevel == 2)
        {
            Instantiate(bulletPrefab, firePoint.position + new Vector3(-0.2f, 0, 0), Quaternion.identity);
            Instantiate(bulletPrefab, firePoint.position + new Vector3(0.2f, 0, 0), Quaternion.identity);
        }
        else if (weaponLevel >= 3)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            Instantiate(bulletPrefab, firePoint.position + new Vector3(-0.4f, 0, 0), Quaternion.identity);
            Instantiate(bulletPrefab, firePoint.position + new Vector3(0.4f, 0, 0), Quaternion.identity);
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerLaser();
    }

    public void ActivateShield()
    {
        shieldPoints += 3; 
        
        if (shieldPoints > 5)
        {
            shieldPoints = 5;
        }

        shieldVisual.SetActive(true);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateShieldUI(shieldPoints);
        }
    }

    public void RestoreFullHealth()
    {
        health = maxHealth;
        Debug.Log("Ship Repaired! Health restored to " + health);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHealthUI(health);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (shieldPoints > 0)
        {
            shieldPoints -= damageAmount;
            
            if (shieldPoints <= 0)
            {
                shieldPoints = 0;
                shieldVisual.SetActive(false);

                // MEDIUM CAMERA SHAKE: Direct feedback when your shield shatters
                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.TriggerShake(0.2f, 0.15f);
                }
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.UpdateShieldUI(shieldPoints);
            }
            return; 
        }

        health -= damageAmount;

        if (health <= 0)
        {
            health = 0;
            Debug.Log("Ship Destroyed!");

            // HEAVY CAMERA SHAKE: Massive shockwave when the ship perishes
            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.TriggerShake(0.6f, 0.5f);
            }

            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            gameObject.SetActive(false); 
            GameManager.Instance.TriggerGameOver(); 
            
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHealthUI(health);
        }
    }

}