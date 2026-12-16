using System.Collections.Generic;
using UnityEngine;

// Moves back and forth between its start position and start + travel, carrying the player.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class MovingPlatform : MonoBehaviour
{
    public Vector2 travel = new Vector2(6, 0);
    public float speed = 2.5f;
    public float waitTime = 0.75f;
    [Tooltip("If on, the platform waits at its start until the player steps on, and goes back when they leave.")]
    public bool waitForRider = false;

    Rigidbody2D rb;
    BoxCollider2D col;
    Vector2 startPos;
    bool goingOut = true;
    float waitTimer;
    ContactFilter2D riderFilter;
    readonly List<Collider2D> riders = new List<Collider2D>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        startPos = rb.position;
        waitTimer = waitTime;
        riderFilter.SetLayerMask(LayerMask.GetMask("Player"));
        riderFilter.useTriggers = false;
    }

    private void FixedUpdate()
    {
        // look for anyone standing on top
        Bounds b = col.bounds;
        Physics2D.OverlapBox(new Vector2(b.center.x, b.max.y + 0.1f), new Vector2(b.size.x, 0.2f), 0f, riderFilter, riders);

        if (waitForRider)
        {
            goingOut = riders.Count > 0;
        }

        Vector2 target = goingOut ? startPos + travel : startPos;

        if (rb.position == target)
        {
            waitTimer -= Time.fixedDeltaTime;
            if (!waitForRider && waitTimer <= 0)
            {
                goingOut = !goingOut;
                waitTimer = waitTime;
            }
            return;
        }

        Vector2 next = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
        Vector2 delta = next - rb.position;
        rb.MovePosition(next);

        // PlayerController overwrites x velocity every step, so friction can't carry the player: move them by hand
        foreach (Collider2D rider in riders)
        {
            Rigidbody2D riderBody = rider.attachedRigidbody;
            if (riderBody != null && riderBody.linearVelocity.y < 1f) // not while jumping off
            {
                riderBody.position += delta;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Vector3 from = Application.isPlaying ? (Vector3)startPos : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(from, from + (Vector3)travel);
        Gizmos.DrawWireCube(from + (Vector3)travel, new Vector3(3, 0.5f, 0));
    }
}
