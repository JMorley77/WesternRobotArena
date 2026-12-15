using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManagerLocal : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private LocalGameManager gameManager;

    [Header("Team Scores")]
    [SerializeField] private int redPoints = 0;
    [SerializeField] private int bluePoints = 0;

    [SerializeField] private TextMeshProUGUI redScoreText;
    [SerializeField] private TextMeshProUGUI blueScoreText;

    [Header("Game Timer")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private int maxPoints = 10;

    [Header("Win Scenes")]
    [SerializeField] private string redWinScene;
    [SerializeField] private string blueWinScene;

    private bool gameEnded = false;

    public int RedPoints => redPoints;
    public int BluePoints => bluePoints;
    public bool GameEnded => gameEnded;

    private void Start()
    {
        if (gameManager == null)
        {
            Debug.LogError("LocalGameManager is missing!");
            return;
        }

        // Update the score and timer UI when the game starts
        UpdateScoreUI();
        UpdateTimerUI();
    }

    #region Point System

    public void RedPointIncrease(int points)
    {
        // Stop scoring points if the game has finished
        if (gameEnded)
        {
            return;
        }

        // Add the specified number of points to the red teams score
        redPoints += points;

        // Refresh the score display and check if win conditions are met
        UpdateScoreUI();
        CheckEndGame();
    }

    public void BluePointIncrease(int points)
    {
        // Stop scoring points if the game has finished
        if (gameEnded)
        {
            return;
        }

        // Add the specified number of points to the blue teams score
        bluePoints += points;

        // Refresh the score display and check if win conditions are met
        UpdateScoreUI();
        CheckEndGame();
    }

    private void UpdateScoreUI()
    {
        // Update the teams score display if the UI reference exists
        if (redScoreText != null)
        {
            redScoreText.text = redPoints + "";
        }

        if (blueScoreText != null)
        {
            blueScoreText.text = bluePoints + "";
        }
    }

    #endregion

    #region Game Timer

    private void Update()
    {
        // Stop updating if the game manager is missing or the game has ended
        if (gameManager == null || gameEnded)
        {
            return;
        }

        // Keep the timer display updated while the game is running
        UpdateTimerUI();

        // Check if the game manager has changed the game state to finished
        if (gameManager.State == LocalGameManager.GameState.Finished)
        {
            // End the game
            EndGame();
        }
    }

    private void UpdateTimerUI()
    {
        // Check if both the timer UI and game manager are assigned 
        if (timerText == null || gameManager == null)
        {
            return;
        }

        // Get the remaining game time from the game manager
        float remainingTime = gameManager.TimeRemaining;

        // Convert the remianing time from seconds into minutes and seconds
        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);

        // Display the timer in a minutes:seconds format
        timerText.text = string.Format("{0:00}:{1:00}",minutes,seconds);
    }

    #endregion

    #region End Game

    private void CheckEndGame()
    {
        // Check whether either team has reached or exceeded the maximum points
        if (redPoints >= maxPoints || bluePoints >= maxPoints)
        {
            // End the game if a team has reached the winning score
            EndGame();
        }
    }

    private void EndGame()
    {
        // Prevent the game from ending more than once
        if (gameEnded)
        {
            return;
        }

        // Set the game ended trigger to prevent any further scoring
        gameEnded = true;

        // Check if both teams have the same score
        if (redPoints == bluePoints)
        {
            Debug.Log("It's a tie!");
            // Add Draw Screen
        }
        // Check if red team has the higher score
        else if (redPoints > bluePoints)
        {
            Debug.Log("Team Red wins!");
            // Load reds win screen
            SceneManager.LoadScene(redWinScene);
        }
        // If neither of the above conditions are true, then blue team has won
        else
        {
            Debug.Log("Team Blue wins!");
            //Load blues win screen
            SceneManager.LoadScene(blueWinScene);
        }

        // Notify the game manager that the match has ended
        if (gameManager != null)
        {
            gameManager.EndMatch();
        }
    }

    #endregion
}