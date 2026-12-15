
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject lobbyPanel;

    [SerializeField] private AudioClip clickSound;

    public void Start()
    {
        // Show main menu panel
        mainMenuPanel.SetActive(true);
        // Hide other panels
        settingsPanel.SetActive(false);
        lobbyPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    public void OpenHowToPlay()
    {
        // Play click sound
        ClickSound();
        // Hide all panels
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        lobbyPanel.SetActive(false);
        // Show how to play panel
        howToPlayPanel.SetActive(true);
    }

    public void OpenLobby()
    {
        // Hide all panels and show lobby panel
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        lobbyPanel.SetActive(true);
        howToPlayPanel.SetActive(false);
    }

    #region HowToPlay
    public void HowToPlay()
    {
        // Play click sound
        ClickSound();
        // Wait until the click sound audio has finished before opening how to play scene
        Invoke(nameof(LoadHowToPlay), clickSound.length);
    }

    private void LoadHowToPlay()
    {
        // Load scene
        SceneManager.LoadScene("HowToPlayScreen");
    }
    #endregion
    
    #region Play Local
    public void PlayLocal()
    {
        // Play click audio
        ClickSound();
        // Wait until the click sound audio has finished before opening the game scene
        Invoke(nameof(LoadPlayLocal), clickSound.length);
    }

    private void LoadPlayLocal()
    {
        // Load scene
        SceneManager.LoadScene("Local");
    }
    #endregion

    #region Restart
    public void Restart()
    {
        // Play click audio
        ClickSound();
        // Wait until the click sound audio has finished before restarting the scene
        Invoke(nameof(LoadRestart), clickSound.length);
    }

    private void LoadRestart()
    {
        // Load scene
        SceneManager.LoadScene("Local");
    }
    #endregion

    #region Return To Main Menu
    public void ReturnToMainMenu()
    {
        // Restore normal game speed in case the game was paused
        Time.timeScale = 1;
        // Play audio
        ClickSound();
        // Wait until the click sound audio has finished before opening the main menu
        Invoke(nameof(LoadMainMenu), clickSound.length);
    }

    private void LoadMainMenu()
    {
        // Load scene
        SceneManager.LoadScene("MainMenu");
    }
    #endregion

    public void OpenSettings()
    {
        // Hide all panels and show settings panel
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
        lobbyPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    public void BackToMainMenu()
    {
        // Play click sound
        ClickSound();
        // Hide all panels and shwo main menu panel
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        lobbyPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    #region Exit Game
    public void ExitGame()
    {
        // Play click sound
        ClickSound();
        // Wait until the click sound audio has finished before quitting the game
        Invoke(nameof(LoadExitGame), clickSound.length);
    }

    private void LoadExitGame()
    {
        // Close the game completely
        Application.Quit();
        Debug.Log("Exit game requested.");
    }
    #endregion

    // Method to play click sound when a button is clicked
    public void ClickSound()
    {
        // Play the click sound
        AudioSource.PlayClipAtPoint(clickSound, Vector3.zero);
    }
}
