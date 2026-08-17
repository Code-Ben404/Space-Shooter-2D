using UnityEngine;
using System.Collections; // Required for Coroutines

public enum EnemyTier 
{ 
    Normal, 
    Moderate, 
    Hard 
}

// NEW: Movement state enum
public enum EnemyMovementStyle
{
    Basic,
    Hover,
    Strafe,
    UTurn,
    Bouncer,
    Loop
}

public class Enemy : MonoBehaviour
{
    [Header("Tier Settings")]
    public EnemyTier currentTier = EnemyTier.Normal;

    [Header("Base Stats")]
    public int baseHealth = 3; 
    public int baseDamage = 1;

    [HideInInspector] public int currentHealth;
    [HideInInspector] public int currentDamage;
    [HideInInspector] public int scoreValue;

    [Header("Loot")]
    public GameObject[] powerUpPrefabs;
    [Range(0f, 1f)] 
    public float dropChance = 100f; 

    [Header("Movement & Stats")]
    public float speed = 1.7f;
    public Vector2 moveDirection = Vector2.down; 
    
    // --- NEW: MOVEMENT TRACKING VARIABLES ---
    public EnemyMovementStyle movementStyle = EnemyMovementStyle.Basic;
    [HideInInspector] public bool lockMovementStyle = false; 
    
    private float targetY; 
    private float strafeCenterX;
    private float loopAngle = 0f;
    private bool hasTriggeredMoveState = false;

    [Header("Combat")]
    public GameObject enemyBulletPrefab;
    public GameObject laserBeam;

    [Tooltip("1 = Sniper, 2 = Spread")]
    public int attackStyle = 1; 
    [HideInInspector] public bool lockAttackStyle = false; 

    private float nextFireTime;

    // --- NEW: DAMAGE FLASH VARIABLES ---
    private SpriteRenderer sr;
    private Color originalColor;
    private Coroutine flashCoroutine;

    [Header("Effects")] public GameObject explosionPrefab;

    [Header("Visuals")]
    [Tooltip("0=Basic, 1=Hover, 2=Strafe, 3=UTurn, 4=Bouncer, 5=Loop")]
    public Sprite[] movementSprites;

    [Tooltip("0=Sniper, 1=Spread, 2=Burst, 3=Radial, 4=Homing")]
    public Sprite[] bulletSprites;
    
    void Awake()
    {
        // Grab the renderer and its original color right as it spawns
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            originalColor = sr.color;
        }
    }

    public void InitializeEnemy()
    {
        ApplyTierStats();
        
        if (!lockAttackStyle)
        {
            DetermineAttackStyle();
        }

        // --- NEW: INITIALIZE MOVEMENT PATTERN ---
        if (!lockMovementStyle)
        {
            // Picks a random pattern from 0 to 5
            movementStyle = (EnemyMovementStyle)Random.Range(0, 6);
        }

        // Set a random height on the screen for the patterns to activate
        targetY = Random.Range(1f, 4.5f);

        // Force diagonal movement if it rolled the Bouncer pattern
        if (movementStyle == EnemyMovementStyle.Bouncer && moveDirection == Vector2.down)
        {
            moveDirection = new Vector2(Random.value > 0.5f ? 0.5f : -0.5f, -0.5f).normalized;
        }

        if (movementSprites != null && movementSprites.Length > (int)movementStyle && sr != null)
        {
            sr.sprite = movementSprites[(int)movementStyle];
        }
    }

    void Update()
    {
        // CHANGED: Use the movement state machine instead of basic Translate
        HandleMovement();

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + GetFireRate(); 
        }
    }

    // --- NEW: THE MOVEMENT STATE MACHINE ---
    private void HandleMovement()
    {
        switch (movementStyle)
        {
            case EnemyMovementStyle.Basic:
                transform.Translate(moveDirection * speed * Time.deltaTime);
                break;

            case EnemyMovementStyle.Hover:
                // Move down until hitting the target height, then just stop
                if (transform.position.y > targetY)
                {
                    transform.Translate(Vector2.down * speed * Time.deltaTime);
                }
                break;

            case EnemyMovementStyle.Strafe:
                if (transform.position.y > targetY && !hasTriggeredMoveState)
                {
                    transform.Translate(Vector2.down * speed * Time.deltaTime);
                }
                else
                {
                    // Lock the Y position and pace left and right on the X axis
                    if (!hasTriggeredMoveState)
                    {
                        hasTriggeredMoveState = true;
                        strafeCenterX = transform.position.x;
                    }
                    float newX = strafeCenterX + Mathf.Sin(Time.time * 2f) * 2.5f;
                    transform.position = new Vector3(newX, transform.position.y, transform.position.z);
                }
                break;

            case EnemyMovementStyle.UTurn:
                if (transform.position.y <= targetY - 2f && !hasTriggeredMoveState)
                {
                    hasTriggeredMoveState = true; 
                }
                
                if (hasTriggeredMoveState)
                {
                    // Smoothly curve the movement vector from Down to Up
                    moveDirection = Vector3.RotateTowards(moveDirection, Vector2.up, 1.5f * Time.deltaTime, 0f);
                }
                transform.Translate(moveDirection * speed * Time.deltaTime);
                break;

            case EnemyMovementStyle.Bouncer:
                // Bounce off the invisible horizontal screen borders
                if (transform.position.x >= 8f) moveDirection.x = -Mathf.Abs(moveDirection.x);
                if (transform.position.x <= -8f) moveDirection.x = Mathf.Abs(moveDirection.x);
                transform.Translate(moveDirection * speed * Time.deltaTime);
                break;

            case EnemyMovementStyle.Loop:
                if (transform.position.y <= targetY && !hasTriggeredMoveState)
                {
                    hasTriggeredMoveState = true;
                    moveDirection = Vector2.down; 
                }

                if (hasTriggeredMoveState && loopAngle < 360f)
                {
                    // Mathematically rotate the velocity vector to perform a circle
                    float rotationSpeed = 200f; 
                    float angleToRotate = rotationSpeed * Time.deltaTime;
                    loopAngle += angleToRotate;
                    
                    float rad = angleToRotate * Mathf.Deg2Rad;
                    float newX = moveDirection.x * Mathf.Cos(rad) - moveDirection.y * Mathf.Sin(rad);
                    float newY = moveDirection.x * Mathf.Sin(rad) + moveDirection.y * Mathf.Cos(rad);
                    moveDirection = new Vector2(newX, newY).normalized;
                }
                else if (loopAngle >= 360f)
                {
                    // Exit the loop and continue straight down
                    moveDirection = Vector2.down;
                }

                transform.Translate(moveDirection * speed * Time.deltaTime);
                break;
        }
    }

    private void DetermineAttackStyle()
    {
        float roll = Random.Range(0f, 100f);

        switch (currentTier)
        {
            case EnemyTier.Normal:
                if (roll < 85f) attackStyle = 1;
                else attackStyle = 2;
                break;
            case EnemyTier.Moderate:
                if (roll < 50f) attackStyle = 1;
                else if (roll < 80f) attackStyle = 3;
                else attackStyle = 2;
                break;
            case EnemyTier.Hard:
                if (roll < 40f) attackStyle = 2;
                else if (roll < 70f) attackStyle = 5;
                else if (roll < 90f) attackStyle = 4;
                else attackStyle = 6;
                break;
        }
    }

    void Shoot()
    {
        switch (attackStyle)
        {
            case 1:
                SpawnBullet(Vector2.down);
                break;
            case 2:
                SpawnBullet(Vector2.down);                               
                SpawnBullet(new Vector2(-0.35f, -1f).normalized); 
                SpawnBullet(new Vector2(0.35f, -1f).normalized);  
                SpawnBullet(new Vector2(-0.75f, -0.75f).normalized); 
                SpawnBullet(new Vector2(0.75f, -0.75f).normalized);  
                break;
            case 3:
                StartCoroutine(FireBurstRoutine());
                break;
            case 4:
                FireRadialCircle();
                break;
            case 5:
                SpawnHomingBullet(Vector2.down);
                break;
            case 6:
                StartCoroutine(FireTelegraphedLaser());
                break;
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayEnemyLaser();
    }

    private float GetFireRate()
    {
        switch (attackStyle)
        {
            case 1: return 1.5f; 
            case 2: return 2.0f; 
            case 3: return 3.0f; 
            case 4: return 3.5f; 
            case 5: return 1.2f; 
            case 6: return 4.0f; 
            default: return 2.0f; 
        }
    }

    System.Collections.IEnumerator FireBurstRoutine()
    {
        for (int i = 0; i < 4; i++) 
        {
            SpawnBullet(Vector2.down);
            yield return new WaitForSeconds(0.15f); 
        }
    }

    void FireRadialCircle()
    {
        int bulletCount = 12; 
        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep;
            float angleRad = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(Mathf.Sin(angleRad), Mathf.Cos(angleRad)).normalized;
            SpawnBullet(direction);
        }
    }

    System.Collections.IEnumerator FireTelegraphedLaser()
    {
        if (laserBeam == null) yield break;

        SpriteRenderer laserSprite = laserBeam.GetComponent<SpriteRenderer>();
        BoxCollider2D laserCollider = laserBeam.GetComponent<BoxCollider2D>();

        Vector3 newScale = laserBeam.transform.localScale;
        newScale.x = transform.localScale.x * 0.8f; 
        laserBeam.transform.localScale = newScale;

        laserBeam.SetActive(true);
        laserCollider.enabled = false; 

        if (laserSprite != null) 
        {
            Color warningColor = laserSprite.color;
            warningColor.a = 0.3f;
            laserSprite.color = warningColor;
        }

        yield return new WaitForSeconds(2f);

        laserCollider.enabled = true; 

        if (laserSprite != null)
        {
            Color activeColor = laserSprite.color;
            activeColor.a = 1f;
            laserSprite.color = activeColor;
        }

        yield return new WaitForSeconds(1f);

        laserBeam.SetActive(false);
    }

    void SpawnBullet(Vector2 direction)
    {
        GameObject bullet = Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<EnemyBullet>().moveDirection = direction;
        
        ApplyBulletSprite(bullet);
    }

    void SpawnHomingBullet(Vector2 direction)
    {
        GameObject bullet = Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);
        EnemyBullet bulletScript = bullet.GetComponent<EnemyBullet>();
        
        bulletScript.moveDirection = direction;
        bulletScript.isHoming = true;
        bulletScript.speed = 1.0f; 
        
        ApplyBulletSprite(bullet); // --- NEW ---
    }

    // --- NEW: HELPER METHOD TO SWAP SPRITES ---
    private void ApplyBulletSprite(GameObject bullet)
    {
        if (bulletSprites != null && bulletSprites.Length > 0)
        {
            SpriteRenderer bulletSR = bullet.GetComponent<SpriteRenderer>();
            if (bulletSR != null)
            {
                // Attack styles are 1 to 5, so we subtract 1 to get array indexes 0 to 4
                int spriteIndex = Mathf.Clamp(attackStyle - 1, 0, bulletSprites.Length - 1);
                bulletSR.sprite = bulletSprites[spriteIndex];
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            Destroy(other.gameObject); 
            TakeDamage(CalculateDynamicBulletDamage());
        }
        else if (other.CompareTag("PlayerLaser")) 
        {
            TakeDamage(2);
        }
    }

    private int CalculateDynamicBulletDamage()
    {
        int basePlayerDamage = 1;
        
        if (GameManager.Instance != null)
        {
            int currentScore = GameManager.Instance.score;
            int scaleFactor = currentScore / 10000; 
            float scaledDamage = basePlayerDamage + (basePlayerDamage * 1.5f * scaleFactor);
            return Mathf.RoundToInt(scaledDamage);
        }
        
        return basePlayerDamage;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        
        // --- NEW: TRIGGER FLASH ---
        if (gameObject.activeInHierarchy)
        {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(FlashRoutine());
        }

        if(currentHealth <= 0)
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
            yield return new WaitForSeconds(0.05f); // Tiny delay so it feels like a fast blink
            sr.color = originalColor;
        }
    }

    private void ApplyTierStats()
    {
        switch(currentTier)
        {
            case EnemyTier.Normal:
                currentHealth = baseHealth;             
                currentDamage = baseDamage; 
                scoreValue = 80;           
                break;
            case EnemyTier.Moderate:
                currentHealth = baseHealth * 4;         
                currentDamage = baseDamage * 2;         
                scoreValue = 160;          
                break;
            case EnemyTier.Hard:
                currentHealth = baseHealth * 10;        
                currentDamage = Mathf.RoundToInt(baseDamage * 3.5f); 
                scoreValue = 280;          
                break;
        }

        if (GameManager.Instance != null && GameManager.Instance.score >= 15000)
        {
            int excessScore = GameManager.Instance.score - 15000;
            int healthScaleMultiplier = excessScore / 8000; 
            
            if (healthScaleMultiplier > 0)
            {
                float finalMultiplier = 1f + (0.5f * healthScaleMultiplier);
                currentHealth = Mathf.RoundToInt(currentHealth * finalMultiplier);
            }
        }
    }

    public void Die()
    {
        Debug.Log("ENEMY DESTROYED: Attempting to add score...");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue); 
        }

        if (Random.value <= dropChance)
        {
            if (powerUpPrefabs != null && powerUpPrefabs.Length > 0)
            {
                int randomIndex = Random.Range(0, powerUpPrefabs.Length);
                Instantiate(powerUpPrefabs[randomIndex], transform.position, Quaternion.identity);
            }
        }
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
        
        Destroy(gameObject);
    }

    void OnBecameInvisible()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosion();
        Destroy(gameObject);
    }
}