
using UnityEngine;

public class SpikeDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(
            "Spike trigger touched by: " + other.name
        );

        KnightHealth health =
            other.GetComponentInParent<KnightHealth>();

        if (health == null)
        {
            Debug.LogWarning(
                "No KnightHealth component found on " +
                other.name
            );
        }

        TryDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        KnightHealth health =
            other.GetComponentInParent<KnightHealth>();

        if (health == null)
            return;

        int healthBefore = health.CurrentHealth;

        health.TakeDamage(damage);

        if (health.CurrentHealth != healthBefore)
        {
            Debug.Log(
                "PLAYER DAMAGED! Health: " +
                healthBefore + " -> " +
                health.CurrentHealth
            );
        }
    }
}
