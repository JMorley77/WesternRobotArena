using UnityEngine;

public class SlashEffect : MonoBehaviour
{
    [SerializeField] private TrailRenderer slashTrail;
    [SerializeField] private TrailRenderer chargedSlashTrail;

    [SerializeField] private float slashDuration = 0.2f;
    [SerializeField] private float chargedSlashDuration = 0.35f;

    private float slashTimer;
    private bool isSlashing;

    private void Awake()
    {
        if (slashTrail != null)
            slashTrail.emitting = false;

        if (chargedSlashTrail != null)
            chargedSlashTrail.emitting = false;
    }

    private void Update()
    {
        if (!isSlashing)
            return;

        slashTimer -= Time.deltaTime;

        if (slashTimer <= 0f)
        {
            if (slashTrail != null)
                slashTrail.emitting = false;

            if (chargedSlashTrail != null)
                chargedSlashTrail.emitting = false;

            isSlashing = false;
        }
    }

    public void PlaySlash()
    {
        Debug.Log("Normal blue slash event triggered");
        PlayTrail(false);
    }

    public void PlayChargedSlash()
    {
        PlayTrail(true);
    }

    private void PlayTrail(bool charged)
    {
        // Stop and clear both trails first
        if (slashTrail != null)
        {
            slashTrail.emitting = false;
            slashTrail.Clear();
        }

        if (chargedSlashTrail != null)
        {
            chargedSlashTrail.emitting = false;
            chargedSlashTrail.Clear();
        }

        if (charged)
        {
            if (chargedSlashTrail != null)
                chargedSlashTrail.emitting = true;

            slashTimer = chargedSlashDuration;
        }
        else
        {
            if (slashTrail != null)
                slashTrail.emitting = true;

            slashTimer = slashDuration;
        }

        isSlashing = true;
    }
}