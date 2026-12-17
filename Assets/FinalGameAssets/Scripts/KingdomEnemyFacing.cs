
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public class KingdomEnemyFacing : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private PlatformChaser chaser;

    [Header("Facing Settings")]
    [SerializeField] private bool reverseFlipX = true;
    [SerializeField] private float movementThreshold = 0.1f;
    [SerializeField] private float targetThreshold = 0.1f;

    private bool facingRight = true;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (chaser == null)
            chaser = GetComponent<PlatformChaser>();
    }

    private void LateUpdate()
    {
        // If actively chasing, face the player.
        if (chaser != null &&
            chaser.isActiveAndEnabled &&
            chaser.target != null)
        {
            float directionToPlayer =
                chaser.target.transform.position.x -
                transform.position.x;

            if (Mathf.Abs(directionToPlayer) >
                targetThreshold)
            {
                facingRight = directionToPlayer > 0f;
                UpdateFacing();
                return;
            }
        }

        // Otherwise, face the direction of movement.
        float horizontalSpeed = rb.linearVelocity.x;

        if (Mathf.Abs(horizontalSpeed) >
            movementThreshold)
        {
            facingRight = horizontalSpeed > 0f;
        }

        UpdateFacing();
    }

    private void UpdateFacing()
    {
        if (spriteRenderer == null)
            return;

        // Reverse when the sprite or parent is
        // oriented opposite to its normal direction.
        spriteRenderer.flipX = reverseFlipX
            ? facingRight
            : !facingRight;
    }
}
