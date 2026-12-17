
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSwordAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackRadius = 0.85f;
    [SerializeField] private float attackOffsetX = 0.85f;
    [SerializeField] private float attackOffsetY = 0f;
    [SerializeField] private float attackCooldown = 0.5f;

    [Header("Targets")]
    [SerializeField] private LayerMask enemyLayers;

    [Header("Animations")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Facing Direction")]
    [SerializeField] private bool facingRight = true;
    [SerializeField] private bool spriteFacesRightByDefault = true;

    private float nextAttackTime;
    private int attackComboIndex = 0;

    private void Awake()
    {
        if (playerAnimator == null)
            playerAnimator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        // Update the direction the character is facing.
        if (keyboard.aKey.isPressed ||
            keyboard.leftArrowKey.isPressed)
        {
            facingRight = false;
        }
        else if (keyboard.dKey.isPressed ||
                 keyboard.rightArrowKey.isPressed)
        {
            facingRight = true;
        }

        UpdateFacing();

        // Press J to attack.
        if (keyboard.jKey.wasPressedThisFrame &&
            Time.time >= nextAttackTime)
        {
            PerformAttack();
        }
    }

    private void UpdateFacing()
    {
        if (spriteRenderer == null)
            return;

        spriteRenderer.flipX =
            spriteFacesRightByDefault
            ? !facingRight
            : facingRight;
    }

    private Vector2 GetAttackPosition()
    {
        float direction = facingRight ? 1f : -1f;

        return (Vector2)transform.position +
            new Vector2(
                attackOffsetX * direction,
                attackOffsetY
            );
    }

    private void PerformAttack()
    {
        nextAttackTime = Time.time + attackCooldown;

        // Play one of the three attack animations.
        PlayAttackAnimation();

        Vector2 attackPosition = GetAttackPosition();

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPosition,
            attackRadius,
            enemyLayers
        );

        HashSet<KingdomEnemyHealth> damaged =
            new HashSet<KingdomEnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            KingdomEnemyHealth enemy =
                hit.GetComponentInParent<KingdomEnemyHealth>();

            if (enemy != null && damaged.Add(enemy))
            {
                enemy.TakeDamage(attackDamage);
            }
        }

        Debug.Log("Player performed sword attack!");
    }

    private void PlayAttackAnimation()
    {
        if (playerAnimator == null)
            return;

        // Clear unused attack triggers.
        playerAnimator.ResetTrigger("Attack1");
        playerAnimator.ResetTrigger("Attack2");
        playerAnimator.ResetTrigger("Attack3");

        // Cycle through the three sword attacks.
        switch (attackComboIndex)
        {
            case 0:
                playerAnimator.SetTrigger("Attack1");
                break;

            case 1:
                playerAnimator.SetTrigger("Attack2");
                break;

            case 2:
                playerAnimator.SetTrigger("Attack3");
                break;
        }

        attackComboIndex = (attackComboIndex + 1) % 3;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            GetAttackPosition(),
            attackRadius
        );
    }
}
