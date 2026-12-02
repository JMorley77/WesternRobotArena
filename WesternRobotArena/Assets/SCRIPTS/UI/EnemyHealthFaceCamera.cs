using UnityEngine;
using UnityEngine.UIElements;

public class EnemyHealthFaceCamera : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        // Get the main camera
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Rotate the health bar to face the camera
        transform.LookAt(mainCamera.transform);
    }
}
