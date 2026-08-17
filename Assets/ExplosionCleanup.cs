using UnityEngine;

public class ExplosionCleanup : MonoBehaviour
{
    void Start()
    {
        // Destroys this particle effect 1.5 seconds after it is created
        Destroy(gameObject, 1.5f);
    }
}