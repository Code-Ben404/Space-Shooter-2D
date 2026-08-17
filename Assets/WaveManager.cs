using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Dependencies")]
    public GameObject enemyPrefab;

    [Header("Boss Settings")]
    public GameObject bossPrefab;
    private int nextBossScore = 8000;
    private GameObject activeBoss;

    [Header("Spawn Settings")]
    public float initialSpawnDelay = 2f;
    public float baseSpawnInterval = 3f;
    private float currentSpawnInterval;

    [Header("Power-Up Settings")]
    public GameObject[] powerUpPrefabs; // Drag your power-up prefabs here in the Inspector!
    public float minPowerUpInterval = 15f; 
    public float maxPowerUpInterval = 30f;

    // Viewport boundaries for spawning
    private float minX = -8f;
    private float maxX = 8f;
    private float spawnY = 6f; 

    void Start()
    {
        currentSpawnInterval = baseSpawnInterval;
        StartCoroutine(WaveRoutine());
        
        // NEW: Start the independent power-up spawner
        StartCoroutine(RandomPowerUpRoutine());
    }

    IEnumerator WaveRoutine()
    {
        yield return new WaitForSeconds(initialSpawnDelay);

        while (true)
        {
            if (activeBoss != null)
            {
                yield return new WaitUntil(() => activeBoss == null);
                yield return new WaitForSeconds(2f); 
            }

            int currentScore = GameManager.Instance != null ? GameManager.Instance.score : 0;
            if (currentScore >= nextBossScore)
            {
                Debug.Log("BOSS INCOMING! Normal waves paused.");
                activeBoss = Instantiate(bossPrefab, new Vector3(0, spawnY + 2f, 0), Quaternion.identity);
                nextBossScore += 8000;
                
                yield return null; 
                continue; 
            }
            
            EnemyTier chosenTier = RollForTier(currentScore);
            bool forceLootDrop = (currentScore >= 15000 && chosenTier == EnemyTier.Normal);

            float formationRoll = Random.Range(0f, 100f);
            
            if (formationRoll <= 25f) // 25% chance
            {
                SpawnRandom(chosenTier, forceLootDrop);
            }
            else if (formationRoll <= 45f) // 20% chance
            {
                SpawnWall(chosenTier, forceLootDrop);
            }
            else if (formationRoll <= 60f) // 15% chance
            {
                SpawnVFormation(chosenTier, forceLootDrop);
            }
            else if (formationRoll <= 75f) // 15% chance
            {
                StartCoroutine(SpawnCascade(chosenTier, forceLootDrop));
            }
            else if (formationRoll <= 85f) // 10% chance
            {
                SpawnPincer(chosenTier, forceLootDrop);
            }
            else if (formationRoll <= 95f) // 10% chance
            {
                StartCoroutine(SpawnGalagaConvoy(chosenTier, forceLootDrop));
            }
            else // 5% chance
            {
                SpawnHorizontalCrossfire(chosenTier, forceLootDrop);
            }

            currentSpawnInterval = Mathf.Max(1.2f, baseSpawnInterval - (currentScore / 10000f));
            
            yield return new WaitForSeconds(currentSpawnInterval);
        }
    }

    private EnemyTier RollForTier(int score)
    {
        float normalPct, modPct, hardPct;

        if (score < 4000)
        {
            float t = (float)score / 4000f;
            normalPct = Mathf.Lerp(100f, 85f, t);
            modPct = Mathf.Lerp(0f, 15f, t);
            hardPct = 0f;
        }
        else if (score < 9000)
        {
            float t = (float)(score - 4000) / (9000 - 4000);
            normalPct = Mathf.Lerp(85f, 72f, t);
            modPct = Mathf.Lerp(15f, 25f, t);
            hardPct = Mathf.Lerp(0f, 3f, t);
        }
        else if (score < 15000)
        {
            float t = (float)(score - 9000) / (15000 - 9000);
            normalPct = Mathf.Lerp(72f, 2f, t);
            modPct = Mathf.Lerp(25f, 38f, t);
            hardPct = Mathf.Lerp(3f, 60f, t);
        }
        else
        {
            normalPct = 2f;
            modPct = 38f;
            hardPct = 60f;
        }

        float roll = Random.Range(0f, 100f);
        if (roll <= normalPct) return EnemyTier.Normal;
        if (roll <= normalPct + modPct) return EnemyTier.Moderate;
        return EnemyTier.Hard;
    }

    // --- FORMATIONS ---

    private void SpawnRandom(EnemyTier tier, bool forceLoot)
    {
        Vector2 spawnPos = new Vector2(Random.Range(minX, maxX), spawnY);
        InstantiateEnemy(spawnPos, tier, forceLoot);
    }

    private void SpawnWall(EnemyTier tier, bool forceLoot)
    {
        float[] xPositions = { -6f, -3f, 0f, 3f, 6f };
        foreach (float x in xPositions)
        {
            Vector2 spawnPos = new Vector2(x, spawnY);
            InstantiateEnemy(spawnPos, tier, forceLoot);
        }
    }
    
    private void SpawnVFormation(EnemyTier tier, bool forceLoot)
    {
        Vector2[] positions = {
            new Vector2(0f, spawnY),           
            new Vector2(-2.5f, spawnY + 1f),   
            new Vector2(2.5f, spawnY + 1f),    
            new Vector2(-5f, spawnY + 2f),     
            new Vector2(5f, spawnY + 2f)       
        };
        foreach (Vector2 pos in positions) InstantiateEnemy(pos, tier, forceLoot);
    }

    private IEnumerator SpawnCascade(EnemyTier tier, bool forceLoot)
    {
        bool leftToRight = Random.value > 0.5f;
        float startX = leftToRight ? -6f : 6f;
        float stepX = leftToRight ? 3f : -3f;

        for (int i = 0; i < 5; i++)
        {
            Vector2 spawnPos = new Vector2(startX + (i * stepX), spawnY);
            InstantiateEnemy(spawnPos, tier, forceLoot);
            yield return new WaitForSeconds(0.25f); 
        }
    }

    private void SpawnPincer(EnemyTier tier, bool forceLoot)
    {
        GameObject leftEnemy = Instantiate(enemyPrefab, new Vector2(-7f, spawnY), Quaternion.identity);
        SetupDirectionalEnemy(leftEnemy, tier, forceLoot, new Vector2(0.5f, -1f).normalized); 

        GameObject rightEnemy = Instantiate(enemyPrefab, new Vector2(7f, spawnY), Quaternion.identity);
        SetupDirectionalEnemy(rightEnemy, tier, forceLoot, new Vector2(-0.5f, -1f).normalized); 
    }

    private IEnumerator SpawnGalagaConvoy(EnemyTier tier, bool forceLoot)
    {
        bool fromLeft = Random.value > 0.5f;
        Vector2 startPos = fromLeft ? new Vector2(-6f, spawnY + 2f) : new Vector2(6f, spawnY + 2f);
        Vector2 travelDirection = fromLeft ? new Vector2(0.6f, -1f).normalized : new Vector2(-0.6f, -1f).normalized;

        for (int i = 0; i < 6; i++) 
        {
            GameObject convoyEnemy = Instantiate(enemyPrefab, startPos, Quaternion.identity);
            SetupDirectionalEnemy(convoyEnemy, tier, forceLoot, travelDirection, 1);
            yield return new WaitForSeconds(0.15f); 
        }
    }

    private void SpawnHorizontalCrossfire(EnemyTier tier, bool forceLoot)
    {
        float randomY = Random.Range(-2f, 3f);

        GameObject leftEnemy = Instantiate(enemyPrefab, new Vector2(-9f, randomY), Quaternion.identity);
        SetupDirectionalEnemy(leftEnemy, tier, forceLoot, Vector2.right, 1);

        GameObject rightEnemy = Instantiate(enemyPrefab, new Vector2(9f, randomY + 1.5f), Quaternion.identity);
        SetupDirectionalEnemy(rightEnemy, tier, forceLoot, Vector2.left, 1);
    }

    private void SetupDirectionalEnemy(GameObject enemyObj, EnemyTier tier, bool forceLoot, Vector2 direction, int forcedAttackStyle = 0)
    {
        Enemy enemyScript = enemyObj.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.currentTier = tier;
            enemyScript.moveDirection = direction; 
            if (forceLoot) enemyScript.dropChance = 1f;

            if (forcedAttackStyle != 0)
            {
                enemyScript.attackStyle = forcedAttackStyle;
                enemyScript.lockAttackStyle = true;
            }
            
            enemyScript.InitializeEnemy(); 
        }
    }

    private void InstantiateEnemy(Vector2 position, EnemyTier tier, bool forceLoot)
    {
        GameObject newEnemy = Instantiate(enemyPrefab, position, Quaternion.identity);
        Enemy enemyScript = newEnemy.GetComponent<Enemy>();

        if (enemyScript != null)
        {
            enemyScript.currentTier = tier;
            if (forceLoot) enemyScript.dropChance = 1f; 
            
            enemyScript.InitializeEnemy(); 
        }
    }

    // --- NEW: INDEPENDENT POWER-UP SPAWNER ---
    private IEnumerator RandomPowerUpRoutine()
    {
        while (true)
        {
            // Pick a random wait time between our min and max
            float waitTime = Random.Range(minPowerUpInterval, maxPowerUpInterval);
            yield return new WaitForSeconds(waitTime);

            // Ensure we have prefabs slotted in the Inspector to avoid errors
            if (powerUpPrefabs != null && powerUpPrefabs.Length > 0)
            {
                // Pick a random power-up from the array
                int randomIndex = Random.Range(0, powerUpPrefabs.Length);
                
                // Pick a random horizontal position along the top of the screen
                Vector2 spawnPos = new Vector2(Random.Range(minX, maxX), spawnY);
                
                // Spawn it!
                Instantiate(powerUpPrefabs[randomIndex], spawnPos, Quaternion.identity);
                Debug.Log("WaveManager: Random Power-Up Dropped!");
            }
        }
    }
}