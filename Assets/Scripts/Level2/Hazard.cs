using UnityEngine;

// Spikes and bottomless pits: hurts the player and sends them back to the last checkpoint.
public class Hazard : MonoBehaviour
{
    public int damage = 20;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable damageable = collision.GetComponent<Damageable>();
        if (damageable == null || !collision.CompareTag("Player")) return;

        damageable.Hit(damage, Vector2.zero);

        if (damageable.IsAlive && Checkpoint.Current != null)
        {
            Rigidbody2D rb = collision.attachedRigidbody;
            rb.linearVelocity = Vector2.zero;
            rb.position = (Vector2)Checkpoint.Current.transform.position + Vector2.up * 0.5f;
        }
    }
}
