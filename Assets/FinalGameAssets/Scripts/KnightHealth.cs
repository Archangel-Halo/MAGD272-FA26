
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KnightHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invulnerabilitySeconds = 1f;
    [SerializeField] private float restartDelay = 1.1f;

    [Header("Animation")]
    [SerializeField] private Animator playerAnimator;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;

    public event Action<int> HealthChanged;

    private float nextDamageTime;
    private bool isDead;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        CurrentHealth = maxHealth;

        if (playerAnimator == null)
            playerAnimator = GetComponent<Animator>();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || isDead ||
            Time.time < nextDamageTime)
            return;

        CurrentHealth = Mathf.Max(
            0, CurrentHealth - amount
        );

        nextDamageTime =
            Time.time + invulnerabilitySeconds;

        // Update the three-heart interface.
        HealthChanged?.Invoke(CurrentHealth);

        if (CurrentHealth > 0)
        {
            // Player survived: play Hurt.
            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger("Hurt");
            }
        }
        else
        {
            // Player died: play Death.
            isDead = true;

            if (playerAnimator != null)
            {
                playerAnimator.ResetTrigger("Hurt");
                playerAnimator.SetTrigger("Death");
            }

            StartCoroutine(RestartLevel());
        }
    }

    private IEnumerator RestartLevel()
    {
        yield return new WaitForSeconds(restartDelay);

        Scene currentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.name);
    }
}
