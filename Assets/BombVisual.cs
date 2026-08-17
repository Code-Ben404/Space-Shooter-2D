using UnityEngine;

public class BombVisual : MonoBehaviour
{
    public float duration = 1.0f;
    public float maxScale = 30f; // How huge it gets
    
    private SpriteRenderer sr;
    private float timer = 0f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        float progress = timer / duration; // Goes from 0 to 1

        // 1. Scale it up rapidly
        float currentScale = Mathf.Lerp(1f, maxScale, progress);
        transform.localScale = new Vector3(currentScale, currentScale, 1f);

        // 2. Fade out the alpha (transparency)
        if (sr != null)
        {
            Color c = sr.color;
            c.a = Mathf.Lerp(1f, 0f, progress);
            sr.color = c;
        }

        // 3. Destroy itself when the animation finishes
        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}