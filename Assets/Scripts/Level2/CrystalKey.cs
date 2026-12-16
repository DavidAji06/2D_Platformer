using UnityEngine;

// Collect every crystal to open the CrystalLock's gate.
public class CrystalKey : MonoBehaviour
{
    public CrystalLock crystalLock;
    [Tooltip("Socket on the lock that lights up when this crystal is collected.")]
    public SpriteRenderer socket;
    public AudioClip pickupSound;
    bool collected = false;
    Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * 3f) * 0.15f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected || !collision.CompareTag("Player")) return;

        collected = true;
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }
        socket.color = Color.white;
        crystalLock.CrystalCollected();
        Destroy(gameObject);
    }
}
