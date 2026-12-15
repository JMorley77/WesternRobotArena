using System.Collections.Generic;
using UnityEngine;

public class HillZoneLocal : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private ScoreManagerLocal scoreManager;
    [SerializeField] private LocalGameManager gameManager;

    [Header("Zone Colours")]
    public GameObject blue;
    public GameObject red;
    public GameObject yellow;
    public GameObject white;

    // Hashsets to track which players are currently inside the hill and not allow more than one instance of the same player
    private HashSet<Collider> redPlayersInZone = new HashSet<Collider>();
    private HashSet<Collider> bluePlayersInZone = new HashSet<Collider>();
    // Timer to control how often the hill checks for players and rewards points
    private float scoreTimer = 0f;

    private void Start()
    {
        // Find the score manager script
        scoreManager = FindAnyObjectByType<ScoreManagerLocal>();
        // Find the game manager script
        gameManager = FindAnyObjectByType<LocalGameManager>();
    }

    private void Update()
    {
        if (scoreManager == null || gameManager == null)
            return;

        if (scoreManager.GameEnded)
            return;

        if (gameManager.State != LocalGameManager.GameState.InGame)
            return;

        // Increase the timer
        scoreTimer += Time.deltaTime;

        // Check the hill once every second
        if (scoreTimer >= 1f)
        {
            // Subtrack a second from the timer and check which team controls the hill
            scoreTimer -= 1f;
            AreaCheck();
        }
    }

    #region Trigger Detection

    private void OnTriggerEnter(Collider other)
    {
        // Check whether the object entering the hill has a Player health component
        PlayerHealthLocal player = other.GetComponent<PlayerHealthLocal>();

        // Ignore objects that arent players or players who are already dead
        if (player == null || player.IsDead)
        {
            return;
        }

        // Listen for the players death event to remove them from the hill
        player.OnPlayerDied += OnPlayerDeath;

        // Check which team the player belongs to and add them to the correct hashset
        if (other.CompareTag("TeamRed"))
        {
            Debug.Log("Team Red is in the hill zone");
            redPlayersInZone.Add(other);
        }
        else if (other.CompareTag("TeamBlue"))
        {
            Debug.Log("Team Blue is in the hill zone");
            bluePlayersInZone.Add(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Get the players health component
        PlayerHealthLocal player = other.GetComponent<PlayerHealthLocal>();

        // Listen for the players death event when they leave the hill
        if (player != null)
        {
            player.OnPlayerDied -= OnPlayerDeath;
        }

        // Remove the player from there teams hashset
        if (other.CompareTag("TeamRed"))
        {
            Debug.Log("Team Red has exited the hill zone");
            redPlayersInZone.Remove(other);
        }
        else if (other.CompareTag("TeamBlue"))
        {
            Debug.Log("Team Blue has exited the hill zone");
            bluePlayersInZone.Remove(other);
        }
    }

    #endregion

    #region Hill Control

    private void AreaCheck()
    {
        // Check whether each team currently has at least one player inside the hill
        bool redTeam = redPlayersInZone.Count > 0;
        bool blueTeam = bluePlayersInZone.Count > 0;

        // If both teams are in the hill, the zone is contested and neither team scores
        if (redTeam && blueTeam)
        {
            Debug.Log("Both teams are contesting the hill!");
            yellow.SetActive(true);
            red.SetActive(false);
            blue.SetActive(false);
            white.SetActive(false);

        }
        // If only red team is inside, they control the hill and earn one point
        else if (redTeam)
        {
            Debug.Log("Team Red is controlling the hill!");
            scoreManager.RedPointIncrease(1);
            yellow.SetActive(false);
            red.SetActive(true);
            blue.SetActive(false);
            white.SetActive(false);
        }
        // If only blue team is inside, they control the hill and earn one point
        else if (blueTeam)
        {
            Debug.Log("Team Blue is controlling the hill!");
            scoreManager.BluePointIncrease(1);
            yellow.SetActive(false);
            red.SetActive(false);
            blue.SetActive(true);
            white.SetActive(false);
        }
        // If neither team is inside the hill, the hill is neutral and no points are awarded
        else if (!blueTeam && !redTeam)
        {
            yellow.SetActive(false);
            red.SetActive(false);
            blue.SetActive(false);
            white.SetActive(true);
        }
    }

    #endregion

    #region Death

    private void OnPlayerDeath(PlayerHealthLocal player)
    {
        // Remove the player from the hill when their death event is triggered
        RemovePlayerFromZone(player);
    }

    private void RemovePlayerFromZone(PlayerHealthLocal player)
    {
        // Get the collider belonging to the player whos died
        Collider playerCollider = player.GetComponent<Collider>();

        // Stop if the player doesnt have a collider
        if (playerCollider == null)
        {
            return;
        }

        // Remove the dead player from both hashsets so they cant contribute to controlling the hill
        bluePlayersInZone.Remove(playerCollider);
        redPlayersInZone.Remove(playerCollider);
    }

    #endregion

    private void OnDisable()
    {
        // Clear both hashsets when the script is disabled to prevent old player references from remaining in the hill
        redPlayersInZone.Clear();
        bluePlayersInZone.Clear();
    }
}
