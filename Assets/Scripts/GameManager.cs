using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum CharacterType { Warrior, Barbarian, Wizard }
    public CharacterType selectedCharacter;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keep between scenes
            Debug.Log("[GameManager] Awake - NEW instance created. ID: " + GetInstanceID());
        }
        else
        {
            Debug.Log("[GameManager] Awake - duplicate found, destroying this one. Surviving instance ID: " + Instance.GetInstanceID());
            Destroy(gameObject);
        }
    }

    public void SelectCharacter(CharacterType character)
    {
        selectedCharacter = (CharacterType)character;
        Debug.Log("[GameManager] SelectCharacter called on instance ID " + GetInstanceID() + " -> set to: " + selectedCharacter);
    }
}