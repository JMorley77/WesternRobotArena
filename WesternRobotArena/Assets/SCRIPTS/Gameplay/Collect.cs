using UnityEngine;
using UnityEngine.InputSystem;

public class Collect : MonoBehaviour
{
    public PowerUpManger powerUpManager;
    private GameObject powerUp;
    private bool canPickUp;

    void Start()
    {
        // Set the pick up status to false when the game starts
        canPickUp = false;
    }

    void Update()
    {
        // Check if the player can collect a power up and E is pressed
        if (canPickUp && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            // Call the pick up method
            PickUp();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player has entered the trigger area of a power up
        if (other.CompareTag("PowerUp"))
        {
            // Store a reference to the power up and allow the player to collect it
            powerUp = other.gameObject;
            canPickUp = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Check if the player has exited the trigger area of the currently available power up
        if (other.gameObject == powerUp)
        {
            // Remove the power up reference and prevent the player from collecting it
            powerUp = null;
            canPickUp = false;
        }
    }

    private void PickUp()
    {
        // Check that a power up is currently available to collect
        if (powerUp == null)
        {
            return;
        }

        // Get the power up component to access its associated power up data
        PowerUp pickup = powerUp.GetComponent<PowerUp>();

        // Pass the power up data to the manager to activate its effect
        powerUpManager.ActivatePowerUp(pickup.powerUpData);

        // Destroy the collected power up object so it cant be collected again
        Destroy(powerUp);

        // Reset the pickup variables after collecting the power up
        powerUp = null;
        canPickUp = false;
    }
}
