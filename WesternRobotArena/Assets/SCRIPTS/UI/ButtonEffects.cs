using UnityEngine;

public class ButtonEffects : MonoBehaviour
{
    [SerializeField] private GameObject[] buttons;
    [SerializeField] private AudioClip bulletSound;
    [SerializeField] private AudioClip bulletSound2;
    [SerializeField] private AudioClip clickSound;

    private int currentButton = 0;
    private float timer = 0;
    [SerializeField] private float delay = 0.3f;
    
    void Start()
    {
        foreach (GameObject button in buttons)
        {
            button.SetActive(false);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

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

            buttons[currentButton].SetActive(true);

            currentButton++;
            timer = 0;
        }
    }

    public void Click()
    {
        AudioSource.PlayClipAtPoint(clickSound, Vector3.zero);
    }
}
