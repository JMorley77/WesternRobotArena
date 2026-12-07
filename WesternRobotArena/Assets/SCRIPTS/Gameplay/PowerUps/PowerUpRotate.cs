using UnityEngine;
using UnityEngine.Rendering;

public class PowerUpRotate : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90;

    void Update()
    {
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}
