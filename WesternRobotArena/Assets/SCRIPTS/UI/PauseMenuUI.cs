
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    public GameObject pauseMenuPanel;
    public GameObject virtualMouse;
    public string mainMenuSceneName = "MainMenu";

    private LocalInputHandler[] inputHandlers;
    private bool isPaused;

    void Start()
    {
        // Hide the pause menu and virtual mouse when the game starts
        pauseMenuPanel.SetActive(false);
        virtualMouse.SetActive(false);
        // Ensure the game runs at normal speed when starting
        Time.timeScale = 1;
        // Set the initail pause state to false
        isPaused = false;
    }

    void Update()
    {
        // Find all currently spawned players
        inputHandlers = FindObjectsByType<LocalInputHandler>(FindObjectsSortMode.None);

        // Loop through all active player input handlers
        foreach (LocalInputHandler handler in inputHandlers)
        {
            // Check if a player has pressed the pause button
            if (handler.PausePressed)
            {
                // If the game is already paused, resume it
                if (isPaused)
                {
                    ResumeGame();
                }
                // Otherwise, pause the game
                else
                {
                    PauseGame();
                }
                // Stop checking other players once the pause button has been detected
                break;
            }
        }
    }

    public void PauseGame()
    {
        // Display the pause menu and virtual mouse
        pauseMenuPanel.SetActive(true);
        virtualMouse.SetActive(true);
        // Freeze the gameplay by setting the time scale to zero
        Time.timeScale = 0;
        // Update the pause state
        isPaused = true;
    }

    public void ResumeGame()
    {
        // Hide the pause menu and mouse
        pauseMenuPanel.SetActive(false);
        virtualMouse.SetActive(false);
        // Restore the gameplay speed
        Time.timeScale = 1;
        // Update the pause state
        isPaused = false;
    }

    public void ReturnToMainMenu()
    {
        // Restore normal time before changing scenes
        Time.timeScale = 1;
        // Load the main menu scene
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
