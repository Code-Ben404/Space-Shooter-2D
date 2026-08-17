using UnityEngine;
using System.Collections;

public class Boss : MonoBehaviour
{
    [Header("Movement Settings")]
    public float entrySpeed = 3f;
    public float stopYPosition = 4f;  
    public float strafeSpeed = 1f;    
    public float strafeDistance = 2f; 

    private bool isInPosition = false;
    private Vector3 centerHoverPosition;

    [Header("Effects")]
    public GameObject explosionPrefab;

    [Header("Weapon Hardpoints")]
    public Transform gunCenter;
    public Transform gunLeft;
    public Transform gunRight;
    public GameObject laserBeam;
    public GameObject enemyBulletPrefab;

    [Header("Boss Stats")]
    public int maxHealth = 500;
    private int currentHealth;

    // --- NEW: DAMAGE FLASH VARIABLES ---
    private SpriteRenderer sr;
    private Color originalColor;
    private Coroutine flashCoroutine;

    [Header("Visuals")]
    [Tooltip("0=Sniper, 1=Spread, 2=Burst, 3=Radial, 4=Homing")]
    public Sprite[] bulletSprites;

    void Awake()
    {
        // Grab the renderer and its original color
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            originalColor = sr.color;
        }
    }

    void Start()
    {
        CalculateDynamicHealth();
        
        if (laserBeam != null) 
        {
            laserBeam.SetActive(false); 
        }
    }

    private void CalculateDynamicHealth()
    {
        if (GameManager.Instance != null)
        {
            int currentScore = GameManager.Instance.score;
            int healthScaleMultiplier = currentScore / 8000; 
            float finalMultiplier = 1f + (0.5f * healthScaleMultiplier);
            
            currentHealth = Mathf.RoundToInt(maxHealth * finalMultiplier);
            Debug.Log("Boss Spawned! Scaled Health: " + currentHealth);
        }
        else
        {
            currentHealth = maxHealth;
        }
    }

    void Update()
    {
        if (!isInPosition)
        {
            transform.Translate(Vector2.down * entrySpeed * Time.deltaTime);
            
            if (transform.position.y <= stopYPosition)
            {
                isInPosition = true;
                centerHoverPosition = transform.position;
                
                StartCoroutine(BossAttackPattern());
                Debug.Log("Boss has arrived! Starting attack cycle...");
            }
        }
        else 
        {
            float newX = centerHoverPosition.x + Mathf.Sin(Time.time * strafeSpeed) * strafeDistance;
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }
    }

    System.Collections.IEnumerator BossAttackPattern()
    {
        while (true)
        {
            Debug.Log("Boss Phase 1: Spread & Snipers");
            float timer = 0f;
            while (timer < 5f)
            {
                // 0 = Sniper Sprite
                SpawnBullet(gunLeft, Vector2.down, 0);
                SpawnBullet(gunRight, Vector2.down, 0);
                
                // 1 = Spread Sprite
                SpawnBullet(gunCenter, Vector2.down, 1);
                SpawnBullet(gunCenter, new Vector2(-0.35f, -1f).normalized, 1);
                SpawnBullet(gunCenter, new Vector2(0.35f, -1f).normalized, 1);
                SpawnBullet(gunCenter, new Vector2(-0.75f, -0.75f).normalized, 1);
                SpawnBullet(gunCenter, new Vector2(0.75f, -0.75f).normalized, 1);
                
                yield return new WaitForSeconds(1.5f);
                timer += 1.5f;
            }

            Debug.Log("Boss Phase 2: Homing & Snipers");
            timer = 0f;
            while (timer < 5f)
            {
                // 0 = Sniper Sprite
                SpawnBullet(gunLeft, Vector2.down, 0);
                SpawnBullet(gunRight, Vector2.down, 0);
                
                // 4 = Homing Sprite
                SpawnHomingBullet(gunCenter, Vector2.down, 4);
                
                yield return new WaitForSeconds(1.5f);
                timer += 1.5f;
            }

            Debug.Log("Boss Phase 3: Radial Circle");
            timer = 0f;
            while (timer < 3f)
            {
                // (Sprite index 3 is handled internally inside FireRadialCircle)
                FireRadialCircle(gunCenter);
                yield return new WaitForSeconds(2.0f);
                timer += 2.0f;
            }

            Debug.Log("Boss Phase 4: Bursts & Triple Laser");
            
            // (Sprite index 2 is handled internally inside FireBurstRoutine)
            StartCoroutine(FireBurstRoutine(gunLeft));
            StartCoroutine(FireBurstRoutine(gunRight));
            
            for (int i = 0; i < 3; i++)
            {
                yield return StartCoroutine(FireBossLaser());
                yield return new WaitForSeconds(0.5f);
            }

            Debug.Log("Cycle Complete! Restarting...");
        }
    }

    // --- HELPER METHODS FOR FIRING ---

    void SpawnBullet(Transform hardpoint, Vector2 direction, int spriteIndex = 0)
    {
        GameObject bullet = Instantiate(enemyBulletPrefab, hardpoint.position, Quaternion.identity);
        bullet.GetComponent<EnemyBullet>().moveDirection = direction;
        
        if (AudioManager.Instance != null) AudioManager.Instance.PlayEnemyLaser();

        ApplyBulletSprite(bullet, spriteIndex);
    }

    void SpawnHomingBullet(Transform hardpoint, Vector2 direction, int spriteIndex = 4)
    {
        GameObject bullet = Instantiate(enemyBulletPrefab, hardpoint.position, Quaternion.identity);
        EnemyBullet bulletScript = bullet.GetComponent<EnemyBullet>();
        
        bulletScript.moveDirection = direction;
        bulletScript.isHoming = true;
        bulletScript.speed = 2.5f;
        
        ApplyBulletSprite(bullet, spriteIndex);
    }

    void FireRadialCircle(Transform hardpoint)
    {
        int bulletCount = 16;
        float angleStep = 360f / bulletCount;
        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)).normalized;
            SpawnBullet(hardpoint, direction, 3); // 3 = Radial Sprite
        }
    }

    System.Collections.IEnumerator FireBurstRoutine(Transform hardpoint)
    {
        for (int i = 0; i < 4; i++)
        {
            SpawnBullet(hardpoint, Vector2.down, 2); // 2 = Burst Sprite
            yield return new WaitForSeconds(0.15f);
        }
    }

    private void ApplyBulletSprite(GameObject bullet, int spriteIndex)
    {
        if (bulletSprites != null && bulletSprites.Length > spriteIndex)
        {
            SpriteRenderer bulletSR = bullet.GetComponent<SpriteRenderer>();
            if (bulletSR != null && bulletSprites[spriteIndex] != null)
            {
                bulletSR.sprite = bulletSprites[spriteIndex];
            }
        }
    }

    System.Collections.IEnumerator FireBossLaser()
    {
        if (laserBeam == null) yield break;

        SpriteRenderer laserSprite = laserBeam.GetComponent<SpriteRenderer>();
        BoxCollider2D laserCollider = laserBeam.GetComponent<BoxCollider2D>();

        laserBeam.SetActive(true);
        laserCollider.enabled = false;
        if (laserSprite != null) 
        { 
            Color c = laserSprite.color; 
            c.a = 0.3f; 
            laserSprite.color = c; 
        }
        
        yield return new WaitForSeconds(1f);

        laserCollider.enabled = true;
        if (laserSprite != null) 
        { 
            Color c = laserSprite.color; 
            c.a = 1f; 
            laserSprite.color = c; 
        }
        
        yield return new WaitForSeconds(1f);

        laserBeam.SetActive(false);
    }

    // --- HEALTH & DAMAGE LOGIC ---

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // --- NEW: TRIGGER FLASH ---
        if (gameObject.activeInHierarchy)
        {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(FlashRoutine());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // --- NEW: FLASH COROUTINE ---
    private IEnumerator FlashRoutine()
    {
        if (sr != null)
        {
            sr.color = Color.white;
            yield return new WaitForSeconds(0.05f); // Fast blink
            sr.color = originalColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBullet")) 
        {
            TakeDamage(CalculateDynamicBulletDamage()); 
            Destroy(other.gameObject); 
        }
        else if (other.CompareTag("PlayerLaser"))
        {
            TakeDamage(20); 
        }
    }

    private int CalculateDynamicBulletDamage()
    {
        int basePlayerDamage = 10;
        
        if (GameManager.Instance != null)
        {
            int currentScore = GameManager.Instance.score;
            int scaleFactor = currentScore / 10000; 
            float scaledDamage = basePlayerDamage + (basePlayerDamage * 1.5f * scaleFactor);
            return Mathf.RoundToInt(scaledDamage);
        }
        
        return basePlayerDamage;
    }

    private void Die()
    {
        Debug.Log("Boss Defeated!");
        
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.TriggerShake(0.6f, 0.5f);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(1500);
        }

        if (explosionPrefab != null)
        {
            GameObject fx = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            fx.transform.localScale = new Vector3(3f, 3f, 3f); // Scale it up x3 so the boss explosion is huge
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosion();
        Destroy(gameObject);
    }
}