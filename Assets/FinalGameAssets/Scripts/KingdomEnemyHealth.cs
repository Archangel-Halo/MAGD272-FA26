
using UnityEngine;
using UnityEngine.Events;

public class KingdomEnemyHealth : MonoBehaviour
{
    [Header("Enemy Health")]
    [SerializeField] private int maxHealth = 2;

    [Header("Animation")]
    [SerializeField] private Animator enemyAnimator;

    [Header("Defeat Event")]
    [SerializeField] private UnityEvent onDefeated;

    public int CurrentHealth { get; private set; }

    private bool isDead;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        CurrentHealth = maxHealth;

        if (enemyAnimator == null)
        {
            enemyAnimator = GetComponent<Animator>();
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        CurrentHealth = Mathf.Max(
            0, CurrentHealth - damage
        );

        Debug.Log(
            gameObject.name + " health: " +
            CurrentHealth + "/" + maxHealth
        );

        // Play the hurt animation if the enemy survives.
        if (CurrentHealth > 0)
        {
            if (enemyAnimator != null)
            {
                enemyAnimator.SetTrigger("Hurt");
            }
        }
        else
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log(
            gameObject.name + " defeated!"
        );

        // Trigger any configured defeat events.
        onDefeated?.Invoke();

        // Remove the defeated enemy.
        Destroy(gameObject);
    }
}
