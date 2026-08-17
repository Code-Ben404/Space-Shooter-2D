using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    public float scrollSpeed = 2f;
    private float height;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        // Gets the exact height of the background image based on how you scaled it
        height = GetComponent<SpriteRenderer>().bounds.size.y; 
    }

    void Update()
    {
        // Move downwards
        transform.Translate(Vector2.down * scrollSpeed * Time.deltaTime);

        // If we have scrolled exactly one full image height, snap back to the start!
        if (transform.position.y < startPosition.y - height)
        {
            transform.position = startPosition;
        }
    }
}