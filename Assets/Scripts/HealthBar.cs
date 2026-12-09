using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    Damageable playerDamageable;
    private bool isInitialized = false;
    private bool gameOverLoading = false;

    public TMP_Text healthBarText;
    public Slider healthSlider;

    public float timerOnceDead = 1f;

    public void SetPlayer(Damageable damageable)
    {
        // If already listening to a previous player, unsubscribe first
        if (playerDamageable != null)
        {
            playerDamageable.healthChanged.RemoveListener(OnPlayerHealthChanged);
        }

        playerDamageable = damageable;

        if (playerDamageable == null)
        {
            Debug.LogError("HealthBar: SetPlayer was called with a null Damageable.");
            return;
        }

        playerDamageable.healthChanged.AddListener(OnPlayerHealthChanged);

        healthSlider.value = CalculateSliderPercentage(playerDamageable.Health, playerDamageable.MaxHealth);
        healthBarText.text = "Health " + playerDamageable.Health + " / " + playerDamageable.MaxHealth;

        isInitialized = true;
    }

    private float CalculateSliderPercentage(float currentHealth, float maxHealth)
    {
        return currentHealth / maxHealth;
    }

    private void OnDisable()
    {
        if (playerDamageable != null)
        {
            playerDamageable.healthChanged.RemoveListener(OnPlayerHealthChanged);
        }
    }

    private void OnPlayerHealthChanged(int newHealth, int maxHealth)
    {
        healthSlider.value = CalculateSliderPercentage(newHealth, maxHealth);
        healthBarText.text = "Health " + newHealth + " / " + maxHealth;
    }

    private void Update()
    {
        if (!isInitialized) return;

        if (playerDamageable.Health <= 0)
        {
            DeathTimer();
        }
    }

    private void DeathTimer()
    {
        if (timerOnceDead > 0)
        {
            timerOnceDead -= Time.deltaTime;
        }

        if (timerOnceDead <= 0 && !gameOverLoading)
        {
            gameOverLoading = true; // otherwise a new load is started every frame until the scene switches
            SceneManager.LoadSceneAsync("Game Over");
            Debug.Log("Death Timer completed");
        }

    }
}