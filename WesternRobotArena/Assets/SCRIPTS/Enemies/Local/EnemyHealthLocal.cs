using UnityEngine;

public class EnemyHealthLocal : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] private EnemyStats enemyStats;

    [Header("Game Manager")]
    [SerializeField] private LocalGameManager gameManager;
    [SerializeField] private ScoreManagerLocal  scoreManager;

    // Audio clips played when the enemy takes damage or dies
    [Header("Audio")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip deathSound;
    // Reference to audio source component
    private AudioSource audioSource;
    private EnemyControllerLocal enemyController;
    public float currentHealth;
    private bool isDead;
    private int targetPlayer;
    private float maxHealth;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Start()
    {
        if (enemyStats == null)
        {
            Debug.LogError("Enemy Stats is missing!");
            enabled = false;
            return;
        }
        maxHealth = enemyStats.maxHealth;
        gameManager = FindFirstObjectByType<LocalGameManager>();
        scoreManager = FindFirstObjectByType<ScoreManagerLocal>();
        // Get the audio source component attached to the enemy
        audioSource = GetComponent<AudioSource>();
        enemyController = GetComponent<EnemyControllerLocal>();
        currentHealth = enemyStats.maxHealth;
    }
    public void SetTargetPlayer(int player)
    {
        targetPlayer = player;
    }
    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(currentHealth - damage, 0f);

        // Play hit sound when the enemy takes damage
        audioSource.PlayOneShot(hitSound);

        Debug.Log("Enemy Health: " + currentHealth);

        if (currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        // Play death sound effect when the enemy dies
        audioSource.PlayOneShot(deathSound);

        isDead = true;

        // Stop the enemys movement
        enemyController.Die();

        Debug.Log(enemyStats.AIName + " Enemy Died");

        if (targetPlayer == 0)
            scoreManager.BluePointIncrease(enemyStats.rewardValue);
        else
            scoreManager.RedPointIncrease(enemyStats.rewardValue);
        // Destroy the enemy after the death sound effect has finished playing
        Destroy(gameObject, deathSound.length);
    }
}
