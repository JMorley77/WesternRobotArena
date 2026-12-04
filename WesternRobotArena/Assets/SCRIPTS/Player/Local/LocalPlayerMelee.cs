
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalPlayerMelee : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerAnimation playerAnimation;
    [SerializeField] private Transform meleePoint;
    [SerializeField] private GameObject meleeIndicator;
    [SerializeField] private MeleeChargeIndicator chargeIndicator;

    private LocalInputHandler input;
    private LocalWeaponManager weaponManager;

    [Header("Normal Melee")]
    [SerializeField] private float meleeRange = 1f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] public float meleeDamage = 25f;

    [Header("Charged Melee")]
    // How long the attack button must be held before the charging animation begins
    [SerializeField] private float chargeStartThreshold = 0.15f;
    [SerializeField] private float fullChargeTime = 1f;
    [SerializeField] private float chargedDamage = 50f;
    [SerializeField] private SphereCollider chargedMeleeHitbox;
    [SerializeField] private float chargedKnockback = 8f;
    [SerializeField] private float chargedCooldown = 0.9f;

    private float nextAttackTime;
    private float chargeStartTime;
    private float attackCharge;

    private bool buttonDown;
    private bool isCharging;
    private bool chargedAttackActive;

    private void Awake()
    {
        input = GetComponent<LocalInputHandler>();
        weaponManager = GetComponent<LocalWeaponManager>();
    }

    private void Update()
    {
        // Cancel charging when melee is unequipped
        if (!weaponManager.MeleeEquipped())
        {
            buttonDown = false;
            isCharging = false;
            chargeIndicator?.Hide();
            return;
        }

        // Begin tracking a melee input when the cooldown has ended
        if (input.ShootPressed && Time.time >= nextAttackTime)
        {
            buttonDown = true;
            isCharging = false;
            chargeStartTime = Time.time;
        }

        if (!buttonDown)
            return;

        float holdTime = Time.time - chargeStartTime;

        // Enter the charging animation after the hold threshold
        if (input.ShootHeld && !isCharging && holdTime >= chargeStartThreshold)
        {
            isCharging = true;
            playerAnimation.StartMeleeCharge();
        }

        // Fill the circular indicator as the attack charges
        if (input.ShootHeld && isCharging)
        {
            float chargeProgress = Mathf.Clamp01(holdTime / fullChargeTime);

            chargeIndicator?.SetChargeProgress(chargeProgress);
        }

        // Release either a quick attack or a fully charged attack
        if (input.ShootReleased)
        {
            buttonDown = false;
            chargeIndicator?.Hide();

            if (holdTime >= fullChargeTime)
                ReleaseChargedAttack();
            else
                PerformQuickAttack();

            isCharging = false;
        }
    }

    private void PerformQuickAttack()
    {
        chargedAttackActive = false;
        attackCharge = 0f;

        if (isCharging)
        {
            // Release the wind up into a normal outward slash
            playerAnimation.ReleaseQuickMelee();
        }
        else
        {
            // Perform the regular melee combo attack
            playerAnimation.SwordAttack();
        }

        nextAttackTime = Time.time + attackCooldown;
    }

    private void ReleaseChargedAttack()
    {
        chargedAttackActive = true;
        attackCharge = 1f;

        playerAnimation.ReleaseChargedMelee();

        nextAttackTime = Time.time + chargedCooldown;
    }

    // Called by Animation Events on normal and charged attacks
    public void MeleeAttack()
    {
        if (meleeIndicator != null)
            StartCoroutine(ShowIndicator());

        float damage = meleeDamage;
        float knockback = 0f;

        if (chargedAttackActive)
        {
            damage = Mathf.Lerp(meleeDamage, chargedDamage, attackCharge);
            knockback = chargedKnockback * attackCharge;
        }

        // Normal attacks use the animated weapon position
        Vector3 attackCenter = meleePoint.position;
        float attackRadius = meleeRange;

        // Charged attacks optionally use a separate SphereCollider
        if (chargedAttackActive && chargedMeleeHitbox != null)
        {
            attackCenter = chargedMeleeHitbox.transform.TransformPoint(chargedMeleeHitbox.center);

            Vector3 scale = chargedMeleeHitbox.transform.lossyScale;

            float largestScale = Mathf.Max(
                Mathf.Abs(scale.x),
                Mathf.Abs(scale.y),
                Mathf.Abs(scale.z)
            );

            attackRadius = chargedMeleeHitbox.radius * largestScale;
        }

        Collider[] hits = Physics.OverlapSphere( attackCenter, attackRadius, ~0, QueryTriggerInteraction.Collide);

        // Prevent multiple hits on characters with multiple colliders
        HashSet<GameObject> damagedTargets = new HashSet<GameObject>();

        foreach (Collider hit in hits)
        {
            // Ignore the attacking players own colliders
            if (hit.transform.root == transform.root)
                continue;

            PlayerHealthLocal playerHealth = hit.GetComponentInParent<PlayerHealthLocal>();

            EnemyHealthLocal enemyHealth = hit.GetComponentInParent<EnemyHealthLocal>();

            if (playerHealth == null && enemyHealth == null)
                continue;

            Transform target;

            if (playerHealth != null)
            {
                target = playerHealth.transform;
            }
            else
            {
                target = enemyHealth.transform;
            }

            GameObject targetObject = target.root.gameObject;

            if (!damagedTargets.Add(targetObject))
                continue;

            // Apply damage to players or enemies
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
            else
                enemyHealth.TakeDamage(damage);

            // Apply knockback to valid charged melee targets
            if (chargedAttackActive && knockback > 0f)
            {
                Vector3 direction = target.position - transform.position;
                direction.y = 0f;

                if (direction.sqrMagnitude > 0.001f)
                {
                    direction.Normalize();

                    LocalCharacterMover targetMover = target.GetComponentInParent<LocalCharacterMover>();

                    if (targetMover != null)
                    {
                        targetMover.ApplyKnockback(direction, knockback);
                    }
                    else
                    {
                        // Physics fallback for non-player objects
                        Rigidbody targetRb = hit.attachedRigidbody ?? hit.GetComponentInParent<Rigidbody>();

                        if (targetRb != null && !targetRb.isKinematic)
                        {
                            targetRb.AddForce( direction * knockback, ForceMode.Impulse);
                        }
                    }
                }
            }

            // Preserve the existing normal melee behaviour
            if (!chargedAttackActive && playerHealth != null)
                break;
        }
    }

    private IEnumerator ShowIndicator()
    {
        meleeIndicator.SetActive(true);

        yield return new WaitForSeconds(0.15f);

        meleeIndicator.SetActive(false);
    }
}
