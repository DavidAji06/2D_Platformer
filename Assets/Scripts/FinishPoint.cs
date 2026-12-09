using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (SceneController.instance != null)
            {
                SceneController.instance.NextLevel();
            }
            else
            {
                Debug.LogError("FinishPoint: no SceneController in this scene, cannot load the next level.");
            }
        }
    }
}
