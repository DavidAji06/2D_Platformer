using UnityEngine;
using Unity.Cinemachine;

public class CharacterSpawner : MonoBehaviour
{
    [Header("Character Prefabs")]
    public GameObject warriorPrefab;
    public GameObject barbarianPrefab;
    public GameObject wizardPrefab;

    [Header("Spawn")]
    public Transform spawnPoint; // optional - if null, uses this object's position

    [Header("Camera")]
    public CinemachineCamera cinemachineCamera; // drag  CinemachineCamera object here

    [Header("Background")]
    public ParallaxEffect[] parallaxLayers; // drag BG1, BG2, BG3 here

    [Header("UI")]
    public HealthBar healthBar; // drag HealthBar UI object here

    void Awake()
    {
        GameObject prefabToSpawn = warriorPrefab; // default fallback

        Debug.Log("[CharacterSpawner] Awake - GameManager.Instance ID: " +
            (GameManager.Instance != null ? GameManager.Instance.GetInstanceID().ToString() : "NULL") +
            " | selectedCharacter: " +
            (GameManager.Instance != null ? GameManager.Instance.selectedCharacter.ToString() : "N/A"));

        if (GameManager.Instance != null)
        {
            switch (GameManager.Instance.selectedCharacter)
            {
                case GameManager.CharacterType.Warrior:
                    prefabToSpawn = warriorPrefab;
                    break;
                case GameManager.CharacterType.Barbarian:
                    prefabToSpawn = barbarianPrefab;
                    break;
                case GameManager.CharacterType.Wizard:
                    prefabToSpawn = wizardPrefab;
                    break;
            }
        }
        else
        {
            Debug.LogWarning("CharacterSpawner: GameManager.Instance is null, defaulting to Warrior.");
        }

        if (prefabToSpawn == null)
        {
            Debug.LogError("CharacterSpawner: No prefab assigned for the selected character type!");
            return;
        }

        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion spawnRot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        GameObject playerInstance = Instantiate(prefabToSpawn, spawnPos, spawnRot);

        // Point the Cinemachine camera at the new player
        if (cinemachineCamera != null)
        {
            CameraTarget camTarget = cinemachineCamera.Target;
            camTarget.TrackingTarget = playerInstance.transform;
            cinemachineCamera.Target = camTarget;
        }
        else
        {
            Debug.LogWarning("CharacterSpawner: No CinemachineCamera assigned, camera will not follow the spawned player.");
        }

        // Tell each parallax background layer to use the new player as its follow target
        if (parallaxLayers != null)
        {
            foreach (ParallaxEffect layer in parallaxLayers)
            {
                if (layer != null)
                {
                    layer.followTarget = playerInstance.transform;
                }
            }
        }

        // Hand the new player's Damageable straight to the HealthBar, skipping the FindGameObjectWithTag race condition
        if (healthBar != null)
        {
            Damageable playerDamageable = playerInstance.GetComponent<Damageable>();
            if (playerDamageable != null)
            {
                healthBar.SetPlayer(playerDamageable);
            }
            else
            {
                Debug.LogError("CharacterSpawner: spawned player has no Damageable component!");
            }
        }
        else
        {
            Debug.LogWarning("CharacterSpawner: No HealthBar assigned, health UI will not be wired up.");
        }
    }
}