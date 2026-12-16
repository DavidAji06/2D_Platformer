using TMPro;
using UnityEngine;

// Floating hint that fades in when the player gets close.
public class TutorialSign : MonoBehaviour
{
    [TextArea] public string message = "Hint";
    public float showDistance = 7f;
    public float fadeSpeed = 4f;
    public TMP_Text text;
    public SpriteRenderer panel;

    Transform player;
    float panelAlpha;
    float alpha = 0f;

    private void Awake()
    {
        panelAlpha = panel.color.a;
        text.text = message;
        SetAlpha(0f);
    }

    private void Update()
    {
        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player"); // spawned by CharacterSpawner
            if (found == null) return;
            player = found.transform;
        }

        bool isClose = Mathf.Abs(player.position.x - transform.position.x) < showDistance
            && Mathf.Abs(player.position.y - transform.position.y) < 6f;
        alpha = Mathf.MoveTowards(alpha, isClose ? 1f : 0f, fadeSpeed * Time.deltaTime);
        SetAlpha(alpha);
    }

    private void SetAlpha(float a)
    {
        text.alpha = a;
        panel.color = new Color(panel.color.r, panel.color.g, panel.color.b, panelAlpha * a);
    }

    private void OnValidate()
    {
        if (text != null) text.text = message; // show the message while editing
    }
}
