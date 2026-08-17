using UnityEngine;

public class LaserBeam : MonoBehaviour
{
    // OnTriggerStay2D runs every single frame an object stays inside the laser beam
    void OnTriggerStay2D(Collider2D other)
    {
        // ADD THIS LINE: It will print the name of anything the laser touches to the Console!
        Debug.Log("The laser is touching: " + other.gameObject.name); 

        if (other.CompareTag("Enemy"))
        {
            Enemy enemyScript = other.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.Die();
            }
        }
    }
}