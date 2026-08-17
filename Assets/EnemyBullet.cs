using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 5f;
    public Vector2 moveDirection = Vector2.down; 

    [Header("Homing Settings")]
    public bool isHoming = false;
    public float turnSpeed = 0.8f; 
    public float homingDuration = 3.5f; 

    private Transform playerTransform;
    private float homingTimer; 


    void Start()
    {
        Destroy(gameObject, 7f);

        homingTimer = homingDuration; 

        // 3. Find the player if it happens to be a homing bullet
        if (isHoming)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }
    }

     void Update()
    {
        // 2. The Tracking Logic (Now with a timer!)
        if (isHoming && playerTransform != null && playerTransform.gameObject.activeInHierarchy)
        {
            // Only home in if the timer hasn't run out
            if (homingTimer > 0)
            {
                Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;
                moveDirection = Vector3.RotateTowards(moveDirection, directionToPlayer, turnSpeed * Time.deltaTime, 0f);
                
                // Tick the timer down
                homingTimer -= Time.deltaTime; 
            }
        }

        // The Movement Logic
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            

            if (player != null)
            {
                player.TakeDamage(1);
            }
                
            Destroy(gameObject); 
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}