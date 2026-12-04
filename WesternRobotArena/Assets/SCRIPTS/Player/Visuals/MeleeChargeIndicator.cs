
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class MeleeChargeIndicator : MonoBehaviour
{
    [Header("Ring Settings")]
    [SerializeField] private float radius = 1.8f;
    [SerializeField] private float lineWidth = 0.06f;
    [SerializeField] private float groundOffset = 0.05f;
    [SerializeField] private int segments = 100;

    [Header("References")]
    [SerializeField] private Transform player;

    private LineRenderer ring;

    private void Awake()
    {
        ring = GetComponent<LineRenderer>();

        if (player == null)
            player = transform;

        ring.useWorldSpace = true;
        ring.loop = false;
        ring.widthMultiplier = lineWidth;
        ring.startColor = Color.white;
        ring.endColor = Color.white;
        ring.numCapVertices = 4;
        ring.numCornerVertices = 4;

        Hide();
    }

    public void SetChargeProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);

        if (progress <= 0f)
        {
            Hide();
            return;
        }

        ring.enabled = true;

        // Amount of circle completed
        float totalAngle = progress * Mathf.PI * 2f;

        // Start directly in front of the player
        Vector3 forward = Vector3.ProjectOnPlane( player.forward, Vector3.up).normalized;

        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.forward;

        Vector3 right = Vector3.Cross(Vector3.up, forward);

        Vector3 center = player.position + Vector3.up * groundOffset;

        int activeSegments = Mathf.Max( 1, Mathf.CeilToInt(segments * progress));

        ring.positionCount = activeSegments + 1;

        for (int i = 0; i <= activeSegments; i++)
        {
            float t = (float)i / activeSegments;
            float angle = totalAngle * t;

            Vector3 direction = forward * Mathf.Cos(angle) + right * Mathf.Sin(angle);

            Vector3 position = center + direction * radius;

            ring.SetPosition(i, position);
        }
    }

    public void Hide()
    {
        if (ring != null)
        {
            ring.enabled = false;
            ring.positionCount = 0;
        }
    }
}
