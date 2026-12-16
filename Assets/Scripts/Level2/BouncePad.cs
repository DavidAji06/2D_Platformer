using UnityEngine;

// Launches the player upwards.
public class BouncePad : MonoBehaviour
{
    public float bounceSpeed = 15f;
    Vector3 startScale;

    private void Awake()
    {
        startScale = transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D collision) { Bounce(collision); }
    private void OnTriggerStay2D(Collider2D collision) { Bounce(collision); }

    private void Bounce(Collider2D collision)
    {
        Rigidbody2D rb = collision.attachedRigidbody;
        if (rb != null && collision.CompareTag("Player") && rb.linearVelocity.y < 1f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceSpeed);
            transform.localScale = new Vector3(startScale.x * 1.2f, startScale.y * 0.5f, startScale.z);
        }
    }

    private void Update()
    {
        // spring back after being squashed
        transform.localScale = Vector3.Lerp(transform.localScale, startScale, 10f * Time.deltaTime);
    }
}
