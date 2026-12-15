using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("PowerUp Prefabs")]
    // Array containing all the power up prefabs that can be spawned
    public GameObject[] powerUpPrefabs;

    [Header("Spawn Points")]
    // Array containing possible locations for where power ups can spawn
    public Transform[] spawnPoints;

    // Settings for how frequently power ups spawn and maximum allowed in the scene
    [Header("Spawn Settings")]
    public float spawnInterval = 10;
    public int maxPowerUps = 5;

    // Timer used to track how long since the last spawn attempt
    private float timer;

    void Update()
    {
        // Increase the timer using the time passed
        timer += Time.deltaTime;

        // Check if it's time to spawn a new power-up
        if (timer >= spawnInterval)
        {
            // Attempt to spawn a power up
            SpawnPowerUp();
            // Reset the timer after spawn attempt
            timer = 0;
        }
    }

    void SpawnPowerUp()
    {
        // Check if there are any power-up prefabs and spawn points available
        if (powerUpPrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            return;
        }

        // Check if the maximum number of power ups has been reached in the scene
        GameObject[] existing = GameObject.FindGameObjectsWithTag("PowerUp");

        // If the maximum number of power ups has been reached, don't spawn another one
        if (existing.Length >= maxPowerUps)
        {
            return;
        }

        // Randomly select a power-up prefab and a spawn point from their arrays
        int prefabIndex = Random.Range(0, powerUpPrefabs.Length);
        int spawnIndex = Random.Range(0, spawnPoints.Length);
        
        Transform spawnPoint = spawnPoints[spawnIndex];

        // Check if theres already an active power up at the spawn point
        foreach (GameObject powerUp in existing)
        {
            // Compare the distance between the existing power up and the selected spawn point
            if (Vector3.Distance(powerUp.transform.position, spawnPoint.position) < 1f)
            {
                // If theres already a power up at the spawn point, don't spawn another one
                return;
            }
        }

        // Spawn a new power up at a spawn point
        Instantiate(powerUpPrefabs[prefabIndex], spawnPoints[spawnIndex].position, Quaternion.identity);
    }
}
