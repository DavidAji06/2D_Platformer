using UnityEngine;

// Opens a gate when hit by any player attack (sword, axe, staff or arrow).
// Must be on the Enemy layer, because that is the only layer PlayerHitbox collides with.
public class StrikeSwitch : MonoBehaviour
{
    public Gate gate;
    public Sprite onSprite;
    bool isOn = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isOn || collision.gameObject.layer != LayerMask.NameToLayer("PlayerHitbox")) return;

        isOn = true;
        GetComponent<SpriteRenderer>().sprite = onSprite;
        gate.Open();
    }
}
