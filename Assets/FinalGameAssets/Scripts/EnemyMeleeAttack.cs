
using UnityEngine;

public class EnemyMeleeAttack : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackRange = 1.3f;
    [SerializeField] private float maxHeightDifference = 0.9f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Attack Animation")]
    [SerializeField] private Animator animator;

    private KnightHealth playerHealth;
    private float nextAttackTime;

    private bool hasAttackTrigger;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        // Check the controller before attempting
        // to trigger an attack animation.
        if (animator != null)
        {
            foreach (AnimatorControllerParameter parameter
                     in animator.parameters)
            {
                if (parameter.name == "Attack" &&
                    parameter.type ==
                    AnimatorControllerParameterType.Trigger)
                {
                    hasAttackTrigger = true;
                    break;
                }
            }
        }
    }

    private void Start()
    {
        if (player != null)
        {
            playerHealth =
                player.GetComponent<KnightHealth>();
        }
    }

    private void Update()
    {
        if (player == null || playerHealth == null)
            return;

        if (Time.time < nextAttackTime)
            return;

        float horizontalDistance = Mathf.Abs(
            player.position.x - transform.position.x
        );

        float verticalDistance = Mathf.Abs(
            player.position.y - transform.position.y
        );

        if (horizontalDistance <= attackRange &&
            verticalDistance <= maxHeightDifference)
        {
            Attack();
        }
    }

    private void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        // Play attack animation if supported
        // by this enemy's Animator Controller.
        if (animator != null && hasAttackTrigger)
        {
            animator.SetTrigger("Attack");
        }

        // Preserve existing damage behavior.
        playerHealth.TakeDamage(attackDamage);

        Debug.Log(gameObject.name + " attacked player!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(
                attackRange * 2f,
                maxHeightDifference * 2f,
                0f
            )
        );
    }
}
