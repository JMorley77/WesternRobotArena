using UnityEngine;
using UnityEngine.UI;

public class StaminaBarUI : MonoBehaviour
{
    [SerializeField] private Image staminaFill;
    private LocalCharacterMover player;

    public void SetPlayer(LocalCharacterMover character)
    {
        // Assign the players movement component to the stamina bar
        player = character;
        // Update the stamina bar 
        UpdateStaminaBar();
    }

    private void Update()
    {
        // Check if the players movement component is assigned
        if (player != null)
        {
            // Continuously update the stamina bar
            UpdateStaminaBar();
        }
    }

    private void UpdateStaminaBar()
    {
        // Calculate the percentage of stamina remaining by dividing current stamina by maximum stamina
        float staminaPercentage = player.CurrentStamina / player.MaxStamina;

        // Update the fill amount of the stamina bar
        staminaFill.fillAmount = Mathf.Clamp01(staminaPercentage);
    }
}
