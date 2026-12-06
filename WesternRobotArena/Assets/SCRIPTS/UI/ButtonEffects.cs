using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ButtonEffects : MonoBehaviour
{
    [SerializeField] private GameObject[] buttons;
    [SerializeField] private AudioClip bulletSound;
    [SerializeField] private AudioClip bulletSound2;
    [SerializeField] private AudioSource backgroundMusic;

    private int currentButton = 0;
    private float timer = 0;
    [SerializeField] private float delay = 0.3f;
    
    void Start()
    {
        // Deactivate all buttons at the start
        foreach (GameObject button in buttons)
        {
            button.SetActive(false);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        // If all buttons are active, do not continue
        if (currentButton >= buttons.Length)
        {
            // If the background music is not playing, start it after the delay
            if (timer >= delay)
            {
                backgroundMusic.Play();
                backgroundMusic.loop = true;
                enabled = false;
            }

            return;
        }

        // If the timer has reached the delay, activate the next button and play the corresponding sound
        if (timer >= delay)
        {
            if (currentButton == 0)
            {
                AudioSource.PlayClipAtPoint(bulletSound, Vector3.zero);
            }
            else
            {
                AudioSource.PlayClipAtPoint(bulletSound2, Vector3.zero);
            }

            // Activate the current button
            buttons[currentButton].SetActive(true);

            // Increment the current button index and reset the timer
            currentButton++;
            timer = 0;
        }
    }
}
