
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class KingdomEnemyAnimationSync : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Animation Settings")]
    [SerializeField] private float movementThreshold = 0.1f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void LateUpdate()
    {
        if (animator == null)
            return;

        float horizontal = rb.linearVelocity.x;
        float vertical = rb.linearVelocity.y;

        if (Mathf.Abs(horizontal) < movementThreshold)
            horizontal = 0f;
        else
            horizontal = Mathf.Sign(horizontal);

        animator.SetFloat(
            "HorizontalSpeed",
            horizontal
        );

        animator.SetFloat(
            "VerticalSpeed",
            vertical
        );
    }
}
