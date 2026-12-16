using System.Collections;
using UnityEngine;

// Shakes when the player lands on it, drops away, then comes back.
public class CrumblingPlatform : MonoBehaviour
{
    public float shakeTime = 0.6f;
    public float respawnTime = 2.5f;
    public float shakeAmount = 0.05f;
    public Transform visual; // child with the sprite, so shaking doesn't move the collider

    Collider2D col;
    SpriteRenderer spriteRenderer;
    bool crumbling = false;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        spriteRenderer = visual.GetComponent<SpriteRenderer>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        bool landedOnTop = collision.collider.bounds.min.y > col.bounds.max.y - 0.1f;

        if (!crumbling && landedOnTop && collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Crumble());
        }
    }

    IEnumerator Crumble()
    {
        crumbling = true;

        for (float t = 0; t < shakeTime; t += Time.deltaTime)
        {
            visual.localPosition = Random.insideUnitCircle * shakeAmount;
            yield return null;
        }

        col.enabled = false;
        for (float t = 0; t < 0.5f; t += Time.deltaTime)
        {
            visual.localPosition += Vector3.down * 6f * Time.deltaTime;
            spriteRenderer.color = new Color(1, 1, 1, 1 - t / 0.5f);
            yield return null;
        }
        spriteRenderer.enabled = false;

        yield return new WaitForSeconds(respawnTime);

        visual.localPosition = Vector3.zero;
        spriteRenderer.color = Color.white;
        spriteRenderer.enabled = true;
        col.enabled = true;
        crumbling = false;
    }
}
