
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
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        lobbyPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    public void OpenHowToPlay()
    {
        ClickSound();
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        lobbyPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    public void OpenLobby()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        lobbyPanel.SetActive(true);
        howToPlayPanel.SetActive(false);
    }

    #region HowToPlay
    public void HowToPlay()
    {
        ClickSound();
        Invoke(nameof(LoadHowToPlay), clickSound.length);
    }

    private void LoadHowToPlay()
    {
        SceneManager.LoadScene("HowToPlayScreen");
    }
    #endregion
    
    #region Play Local
    public void PlayLocal()
    {
        ClickSound();
        Invoke(nameof(LoadPlayLocal), clickSound.length);
    }

    private void LoadPlayLocal()
    {
        SceneManager.LoadScene("Local");
    }
    #endregion

    #region Restart
    public void Restart()
    {
        ClickSound();
        Invoke(nameof(LoadRestart), clickSound.length);
    }

    private void LoadRestart()
    {
        SceneManager.LoadScene("Local");
    }
    #endregion

    #region Return To Main Menu
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1;
        ClickSound();
        Invoke(nameof(LoadMainMenu), clickSound.length);
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    #endregion

    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
        lobbyPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    public void BackToMainMenu()
    {
        ClickSound();
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        lobbyPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    #region Exit Game
    public void ExitGame()
    {
        ClickSound();
        Invoke(nameof(LoadExitGame), clickSound.length);
    }

    private void LoadExitGame()
    {
        Application.Quit();
        Debug.Log("Exit game requested.");
    }
    #endregion

    // Method to play click sound when a button is clicked
    public void ClickSound()
    {
        AudioSource.PlayClipAtPoint(clickSound, Vector3.zero);
    }
}
