using UnityEngine;
using TMPro; // Required for text elements
using UnityEngine.SceneManagement; // Required for reloading the level

public class GameManager : MonoBehaviour
{
    // The Singleton allows any other script (like the Player or Enemy) to instantly find the GameManager
    public static GameManager Instance;

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI shieldText;
    public GameObject gameOverUI;

    [Header("UI Visuals")]
    public GameObject[] lifeIcons; // Moved inside the class so it compiles correctly

    [Header("Smart Bomb Settings")]
    public int maxBombs = 3;
    public int bombCount = 0; 
    private int nextBombScore = 5000;

    [Header("Smart Bomb UI & Effects")]
    public TextMeshProUGUI bombText;
    public GameObject bombEffectPrefab; // Drag a massive particle explosion or flash here

    public int score = 0;
    public bool isGameOver = false;

    // Assumed variable based on your Destroy call in TriggerGameOver
    public GameObject spawner; 

    void Awake()
    {
        Instance = this; 
    }

    void Update()
    {
        // Listen for the 'R' key to restart the game, but only if the Game Over state is active
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            // Unfreeze the game before restarting so it doesn't reload stuck
            Time.timeScale = 1f; 
            
            // Reloads the current active scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void AddScore(int amount)
    {
        Debug.Log("AddScore was called! Adding: " + amount);
        score += amount;
        
        // 1. UPDATE THE UI TEXT
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
        
        if (score >= nextBombScore)
        {
            // Push the threshold up by 5,000
            nextBombScore += 5000;

            
            // Only give the bomb if under the cap
            if (bombCount < maxBombs)
            {
                bombCount++;
                if (bombCount < maxBombs)
                {
                bombCount++;
                UpdateBombUI(); // --- NEW ---
                Debug.Log("SMART BOMB ACQUIRED! Total Bombs: " + bombCount);
                }
                Debug.Log("SMART BOMB ACQUIRED! Total Bombs: " + bombCount);
            }
            else
            {
                Debug.Log("MAX BOMBS REACHED! Use them or lose them!");
            }
        }
    }

    public void UpdateBombUI()
    {
        if (bombText != null)
        {
            bombText.text = "BOMBS: " + bombCount;
        }
    }

    public void UpdateHealthUI(int currentHealth)
    {
        // Prevent the UI from displaying negative health if the player takes massive damage
        if (currentHealth < 0) currentHealth = 0;
        
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth;
        }

        // Toggle visual life icons based on current health
        if (lifeIcons != null && lifeIcons.Length > 0)
        {
            for (int i = 0; i < lifeIcons.Length; i++)
            {
                // Turn the icon ON if 'i' is less than currentHealth. Otherwise, turn it OFF.
                lifeIcons[i].SetActive(i < currentHealth);
            }
        }
    }

    public void UpdateShieldUI(int currentShield)
    {
        if (shieldText != null)
        {
            shieldText.text = "Shield: " + currentShield;
        }
    }

    public void TriggerGameOver()
    {
        isGameOver = true;
        
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true); // Unhide the giant Game Over text
        }
        
        // Freeze all time-based movement and spawning
        Time.timeScale = 0f; 
        
        if (spawner != null)
        {
            Destroy(spawner.gameObject);
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayGameOver();
    }
}