
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class KingdomGuardianAnimationSync : MonoBehaviour
{
    [Header("Animator")]
    [SerializeField] private Animator animator;

    [Header("Movement Detection")]
    [SerializeField]
    private float minimumMovementSpeed = 0.05f;

    private Rigidbody2D rb;

    private static readonly int HorizontalSpeed =
        Animator.StringToHash("HorizontalSpeed");

    private static readonly int VerticalSpeed =
        Animator.StringToHash("VerticalSpeed");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void LateUpdate()
    {
        if (animator == null || rb == null)
            return;

        Vector2 velocity = rb.linearVelocity;

        // Absolute value makes walking work
        // when moving either left or right.
        float horizontalSpeed = Mathf.Abs(velocity.x);

        if (horizontalSpeed < minimumMovementSpeed)
        {
            horizontalSpeed = 0f;
        }

        animator.SetFloat(
            HorizontalSpeed,
            horizontalSpeed
        );

        animator.SetFloat(
            VerticalSpeed,
            velocity.y
        );
    }
}
