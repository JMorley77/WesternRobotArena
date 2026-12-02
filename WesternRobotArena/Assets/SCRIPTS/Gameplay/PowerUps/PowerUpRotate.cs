using UnityEngine;
using UnityEngine.Rendering;

public class PowerUpRotate : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90;

    private Vector3 startPos;
    [SerializeField] private float bobHeight = 0.2f;
    private float bobSpeed = 2;

    void Start()
    {
        startPos = transform.position;
        
    }

    void Update()
    {
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);

        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed * bobHeight);

        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }
}
