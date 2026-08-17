using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip playerLaserSound;
    public AudioClip enemyLaserSound;
    public AudioClip explosionSound;
    public AudioClip powerUpSound;
    
    // --- NEW AUDIO CLIPS ---
    public AudioClip gameOverSound;
    public AudioClip playerBeamSound;
    public AudioClip enemyBeamSound;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlayPlayerLaser() { if (playerLaserSound) sfxSource.PlayOneShot(playerLaserSound, 0.7f); }
    public void PlayEnemyLaser() { if (enemyLaserSound) sfxSource.PlayOneShot(enemyLaserSound, 0.4f); }
    public void PlayExplosion() { if (explosionSound) sfxSource.PlayOneShot(explosionSound, 0.8f); }
    public void PlayPowerUp() { if (powerUpSound) sfxSource.PlayOneShot(powerUpSound, 1f); }
    
    // --- NEW METHODS ---
    public void PlayGameOver() { if (gameOverSound) sfxSource.PlayOneShot(gameOverSound, 1f); }
    public void PlayPlayerBeam() { if (playerBeamSound) sfxSource.PlayOneShot(playerBeamSound, 0.8f); }
    public void PlayEnemyBeam() { if (enemyBeamSound) sfxSource.PlayOneShot(enemyBeamSound, 0.8f); }
}