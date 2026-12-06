using UnityEngine;

public class StartingAnim : MonoBehaviour
{
    [SerializeField] private Animator burstAnim;
    [SerializeField] private Animator playAnim;
    [SerializeField] private Animator dividerAnim;
    [SerializeField] private GameObject startingPanel;
    [SerializeField] private LocalGameManager localGameManager;

    private bool animationStarted = false;

    private void Update()
    {
        if (localGameManager.State == LocalGameManager.GameState.Starting)
        {
            if (!animationStarted)
            {
                // Activate the animators game objects
                startingPanel.SetActive(true);
                burstAnim.gameObject.SetActive(true);
                playAnim.gameObject.SetActive(true);
                dividerAnim.gameObject.SetActive(true);

                // Indicate that the animation has started
                animationStarted = true;
            }
        }
        else
        {
            // Deactivate the animators game objects
            startingPanel.SetActive(false);
            burstAnim.gameObject.SetActive(false);
            playAnim.gameObject.SetActive(false);
            dividerAnim.gameObject.SetActive(false);

            // Indicate that the animation has stopped
            animationStarted = false;
        }
    }
}
