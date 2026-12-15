using UnityEngine;

// Enum for different types of power-ups availble in the game
public enum PowerUpType
{
    Speed,
    Invincibility,
    Damage
}
// Scriptable object used to store the setting for individual power ups
[CreateAssetMenu(fileName = "NewPowerUp", menuName = "PowerUps/PowerUp")]
public class PowerUpData : ScriptableObject
{
    // Determines what type of power up will be activated
    public PowerUpType powerUpType;
    // Determine the length the power up will last
    public float durationOfPowerUp = 10;
    // Determine how much the players speed is multiplied by
    public float speedMultiplier = 2;
    // Determine how much additional damage is added to the melee and shooting attacks
    public float damageIncrease = 15;
}
