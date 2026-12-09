using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Lives in each level (inside the GameManager prefab). It is scene-local on purpose:
// each level's own copy registers itself, so its transition canvas and settings are the ones used.
public class SceneController : MonoBehaviour
{
    public static SceneController instance;
    [SerializeField] Animator transitionAnim;
    [Tooltip("Scene to load when the finish point is reached. Leave empty to load the next scene in Build Settings.")]
    [SerializeField] string levelName;
    [Tooltip("Scene to load after the last scene in Build Settings.")]
    [SerializeField] string afterLastLevel = "Main Menu";

    bool isLoading = false;

    private void Awake()
    {
        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public void NextLevel()
    {
        if (isLoading) return; // finish point can be touched several times
        isLoading = true;
        StartCoroutine(LoadLevel());
    }

    IEnumerator LoadLevel()
    {
        if (transitionAnim != null)
        {
            transitionAnim.SetTrigger("End");
        }
        yield return new WaitForSeconds(1);

        if (!string.IsNullOrEmpty(levelName))
        {
            SceneManager.LoadSceneAsync(levelName);
        }
        else
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadSceneAsync(nextIndex);
            }
            else
            {
                SceneManager.LoadSceneAsync(afterLastLevel);
            }
        }
        // The new scene's transition animator starts in its "LevelStart" state, so no "Start" trigger is needed here.
    }
}
