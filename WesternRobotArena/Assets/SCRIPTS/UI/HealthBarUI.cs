using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    private PlayerHealthLocal playerHealth;

    public void SetPlayer(PlayerHealthLocal health)
    {
        // Assign the players health component to the health bar
        playerHealth = health;
        // Update the health bar
        UpdateHealthBar();
    }

    private void Update()
    {
        // Check if the health bar has been assigned
        if (playerHealth != null)
        {
            // Continuously update the health bar
            UpdateHealthBar();
        }
    }

    private void UpdateHealthBar()
    {
        // Calculate the percentage of health remaining by dividing the current health by maximum health
        float healthPercentage = playerHealth.CurrentHealth / playerHealth.MaxHealth;
        // Update the fill amount of the health bar
        healthFill.fillAmount = Mathf.Clamp01(healthPercentage);
    }
}
