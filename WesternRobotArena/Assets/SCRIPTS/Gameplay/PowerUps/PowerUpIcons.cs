using UnityEngine;

public class PowerUpIcons : MonoBehaviour
{
    [Header("Power Up Icons")]
    // Green
    [SerializeField] private GameObject speedIcon;
    // Red
    [SerializeField] private GameObject damageIcon;
    // Blue
    [SerializeField] private GameObject invincibilityIcon;

    // Activate the corresponding icon based on the power up type and whether it is active or not
    public void ActivateIcon(PowerUpType type, bool isActive)
    {
        // Check which type of power up is being activated or deactivated
        switch (type)
        {
            case PowerUpType.Speed:
                speedIcon.SetActive(isActive);
                break;

            case PowerUpType.Damage:
                damageIcon.SetActive(isActive);
                break;

            case PowerUpType.Invincibility:
                invincibilityIcon.SetActive(isActive);
                break;
        }
    }
}
