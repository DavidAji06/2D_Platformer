using UnityEngine;

// The last checkpoint touched is where a Hazard sends the player back to.
public class Checkpoint : MonoBehaviour
{
    public static Checkpoint Current { get; private set; }

    public Sprite activeSprite;
    public bool startsActive = false;
    SpriteRenderer spriteRenderer;
    Sprite inactiveSprite;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        inactiveSprite = spriteRenderer.sprite;
        if (startsActive) Activate();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) Activate();
    }

    private void Activate()
    {
        if (Current != null) Current.spriteRenderer.sprite = Current.inactiveSprite;
        Current = this;
        spriteRenderer.sprite = activeSprite;
    }
}
