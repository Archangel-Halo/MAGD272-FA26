
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrolChase : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Detection")]
    [SerializeField] private float chaseDistance = 5f;
    [SerializeField] private float chaseHeightLimit = 2f;

    [Header("Patrol Settings")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float patrolHalfWidth = 2f;

    private Rigidbody2D rb;
    private PlatformChaser chaser;

    private float startingX;
    private int patrolDirection = 1;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        chaser = GetComponent<PlatformChaser>();

        startingX = transform.position.x;

        if (chaser != null)
        {
            chaser.enabled = false;
        }
    }

    private void FixedUpdate()
    {
        bool shouldChase = false;

        if (player != null)
        {
            float horizontalDistance = Mathf.Abs(
                player.position.x - transform.position.x
            );

            float verticalDistance = Mathf.Abs(
                player.position.y - transform.position.y
            );

            shouldChase =
                horizontalDistance <= chaseDistance &&
                verticalDistance <= chaseHeightLimit;
        }

        // The existing PlatformChaser takes control
        // only while the player is nearby.
        if (chaser != null)
        {
            chaser.enabled = shouldChase;

            if (shouldChase)
                return;
        }

        // Patrol back and forth when not chasing.
        float leftBoundary =
            startingX - patrolHalfWidth;

        float rightBoundary =
            startingX + patrolHalfWidth;

        if (transform.position.x >= rightBoundary)
        {
            patrolDirection = -1;
        }
        else if (transform.position.x <= leftBoundary)
        {
            patrolDirection = 1;
        }

        rb.linearVelocity = new Vector2(
            patrolDirection * patrolSpeed,
            rb.linearVelocity.y
        );
    }
}
