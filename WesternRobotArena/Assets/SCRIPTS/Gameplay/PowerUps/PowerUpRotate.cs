using UnityEngine;
using UnityEngine.Rendering;

public class PowerUpRotate : MonoBehaviour
{
    // How quickly the power up rotates in the scene
    [SerializeField] private float rotationSpeed = 90;

    void Update()
    {
        // Rotate the power up around its x axis every frame
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}
