
using UnityEngine;
using UnityEngine.InputSystem;

public class LocalPlayerShooter : MonoBehaviour
{
    private LocalInputHandler input;
    private LocalWeaponManager weaponManager;
    private PlayerAnimation animation;

    [SerializeField]
    private GameObject bulletPrefab;

    [SerializeField]
    private GameObject ammoIndicator;

    [SerializeField]
    private Transform gun;

    [SerializeField]
    private float fireRate = 5f;

    private float nextFireTime;

    [Header("Ammo")]
    [SerializeField] private int magSize = 5;
    [SerializeField] private int currentAmmo = 5;
    //[SerializeField] private int reloadTime = 2;

    private bool isReloading;
    private float reloadTimer;

    [Header("Animation")]
    [SerializeField] private PlayerAnimation playerAnimation;

    // Audio clips used for shooting, reloading and when the magazine is empty
    [Header("Audio")]
    [SerializeField] private AudioClip rifleShootSound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private AudioClip emptyMagSound;
    // Reference to the audio source component used to play the weapon sound effects
    private AudioSource audioSource;

    private void Awake()
    {
        input = GetComponent<LocalInputHandler>();
        weaponManager = GetComponent<LocalWeaponManager>();
        // Get the audio source component attached to the player
        audioSource = GetComponent<AudioSource>();
        animation = GetComponent<PlayerAnimation>();
    }

    private void Update()
    {
        // Check if the player is currently reloading
        if (isReloading)
        {
            // Check whether the reload timer has finished
            if (Time.time >= reloadTimer)
            {
                // Refill the ammo
                currentAmmo = magSize;
                // Mark the reloading process as finished
                isReloading = false;
            }
            // Prevent the player from performing other shooting actions while reloading
            return;
        }

        // Check if the player has pressed the reload button
        if (input.ReloadPressed)
        {
            // Only allow reloading if the mag isnt full
            if (currentAmmo < magSize)
            {
                // Set the reloading state to true
                isReloading = true;
                // Use the reload sounds length to determine how long the reload takes
                reloadTimer = Time.time + reloadSound.length;
                // Play the reload sound effect
                audioSource.PlayOneShot(reloadSound);
                // Stop the shooting animation and play the reload animation
                animation.Shoot(false);
                animation.Reload();
            }
            // Prevent other shooting actions from happening
            return;
        }
        
        if (!weaponManager.GunEquipped())
        {
            playerAnimation.Shoot(false);
            return;
        }

        playerAnimation.Shoot(input.ShootHeld);
        if (input.ShootHeld && Time.time >= nextFireTime)
        {
            if (currentAmmo > 0)
            {
                // Delay the shooting to sync with the animation
                Invoke(nameof(Shoot), 0.3f);
                //Shoot();
                ammoIndicator.SetActive(false);

                currentAmmo--;

                nextFireTime = Time.time + 1f / fireRate;
            }
            else
            {
                // Play the empty magazine sound when the player tries to shoot without ammo
                audioSource.PlayOneShot(emptyMagSound);
                animation.Shoot(false);
                ammoIndicator.SetActive(true);
                nextFireTime = Time.time + 1f / fireRate;
            }

        }
    }

    private void Shoot()
    {
        var bullet = Instantiate(bulletPrefab, gun.position, gun.rotation);
        
        // Play the audio effect when the bullet is fired
        audioSource.PlayOneShot(rifleShootSound);
        // Reduce the volume to make the audio quieter
        audioSource.volume = 0.3f;

        var bulletScript = bullet.GetComponent<LocalBullet>();
        bulletScript.SetOwner(gameObject);
    }
}
