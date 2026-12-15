using UnityEngine;

public class PowerUpManger : MonoBehaviour
{
    [Header("References")]
    public LocalCharacterMover playerMovement;
    public PlayerHealthLocal localHealth;
    public PlayerHealth multiplayerHealth;
    public LocalPlayerMelee playerMelee;
    public LocalBullet bullet;

    [Header("Power Up Icons")]
    public PowerUpIcons powerUpIcons;

    // Store the original values for speed and damage (melee and shooting)
    private float originalSpeed;
    private float originalMeleeDamage;
    private float originalShootDamage;

    // Timers for each power up type
    private float speedTimer;
    private float invincibilityTimer;
    private float damageTimer;

    // Checks if a power up is currently active
    private bool isSpeedActive;
    private bool isInvincibilityActive;
    private bool isDamageActive;

    // Default duration used for power up effects
    public float timeDuration = 10;

    public void Start()
    {
        // Store the original movement speed
        if(playerMovement != null)
        {
            originalSpeed = playerMovement.moveSpeed;
        }

        // Store the original melee damage
        if (playerMelee != null)
        {
            originalMeleeDamage = playerMelee.meleeDamage;
        }

        // Store the original bullet damage
        if (bullet != null)
        {
            originalShootDamage = bullet.bulletDamage;
        }
    }

    void Update()
    {
        // Speed timer. Runs while the speed power up is active
        if (isSpeedActive)
        {
            // Decrease the speed power up timer over time
            speedTimer -= Time.deltaTime;

            // If the timer has run out, reset the players speed
            if (speedTimer <= 0)
            {
                playerMovement.moveSpeed = originalSpeed;
                isSpeedActive = false;

                // Hide the speed icon when effect has finished
                if (powerUpIcons != null)
                {
                    powerUpIcons.ActivateIcon(PowerUpType.Speed, false);
                }
            }
        }

        // Invincibility timer. Runs while the invincibility power up is active
        if (isInvincibilityActive)
        {
            // Decrease the invincibility power up timer over time
            invincibilityTimer -= Time.deltaTime;

            // If the timer has run out, deactivate the invincibility power up
            if (invincibilityTimer <= 0)
            {
                isInvincibilityActive = false;

                // Hide the invincibility icon when effect has finished
                if (powerUpIcons != null)
                {
                    powerUpIcons.ActivateIcon(PowerUpType.Invincibility, false);
                }
            }
        }

        // Damage timer. Runs while the damage power up is active
        if (isDamageActive)
        {
            // Decrease the damage power up timer over time
            damageTimer -= Time.deltaTime;

            // If the timer has run out, restore the players damage
            if (damageTimer <= 0)
            {
                playerMelee.meleeDamage = originalMeleeDamage;
                bullet.bulletDamage = originalShootDamage;
                isDamageActive = false;

                // Hide the damage icon when effect has finished
                if (powerUpIcons != null)
                {
                    powerUpIcons.ActivateIcon(PowerUpType.Damage, false);
                }
            }
        }
    }

    public void ActivatePowerUp(PowerUpData data)
    {
        // Check that valid power up data has been provided
        if (data == null)
        {
            return;
        }

        // Activate the appropriate power up based on its type
        switch (data.powerUpType)
        {
            case PowerUpType.Speed:
                Speed(data);
                break;
            case PowerUpType.Invincibility:
                Invincibility(data);
                break;
            case PowerUpType.Damage:
                Damage(data);
                break;
        }
    }

    private void Speed(PowerUpData data)
    {
        // If the speed power up is already active, store the current speed values
        if (!isSpeedActive)
        {
            originalSpeed = playerMovement.moveSpeed;
        }

        // Increase the players speed by the multiplier
        playerMovement.moveSpeed = originalSpeed * data.speedMultiplier;

        // Set the speed timer
        speedTimer = data.durationOfPowerUp;

        // Mark the speed power up as active
        isSpeedActive = true;

        // Show the speed icon
        if (powerUpIcons != null)
        {
            powerUpIcons.ActivateIcon(PowerUpType.Speed, true);
        }

        Debug.Log("Speed power-up activated for " + data.durationOfPowerUp + " seconds!");
    }

    private void Invincibility(PowerUpData data)
    {
        // Activate invincibility for the local player and set the timer
        if (localHealth != null)
        {
            localHealth.Invincibility(data.durationOfPowerUp);
        }

        // Activate invincibility for the multiplayer player and set the timer
        if (multiplayerHealth != null)
        {
            multiplayerHealth.Invincibility(data.durationOfPowerUp);
        }

        // Set the invincibility timer
        invincibilityTimer = data.durationOfPowerUp;

        // Mark the invincibility power up as active
        isInvincibilityActive = true;

        // Show the invincibility icon
        if (powerUpIcons != null)
        {
            powerUpIcons.ActivateIcon(PowerUpType.Invincibility, true);
        }

        Debug.Log("Invincibility power-up activated for " + data.durationOfPowerUp + " seconds!");
    }

    private void Damage(PowerUpData data)
    {
        // If the damage power up is already active, store the current damage values
        if (!isDamageActive)
        {
            originalMeleeDamage = playerMelee.meleeDamage;
            originalShootDamage = bullet.bulletDamage;
        }

        // Increase the players melee and bullet damage by the damage increase value
        playerMelee.meleeDamage = originalMeleeDamage + data.damageIncrease;
        bullet.bulletDamage = originalShootDamage + data.damageIncrease;

        // Set the damage timer
        damageTimer = data.durationOfPowerUp;

        // Mark the damage power up as active
        isDamageActive = true;

        // Show the damage icon
        if (powerUpIcons != null)
        {
            powerUpIcons.ActivateIcon(PowerUpType.Damage, true);
        }

        Debug.Log("Damage power-up activated for " + data.durationOfPowerUp + " seconds!");
    }
}