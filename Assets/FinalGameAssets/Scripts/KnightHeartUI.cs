
using UnityEngine;
using UnityEngine.UI;

public class KnightHeartUI : MonoBehaviour
{
    [Header("Player Health")]
    [SerializeField] private KnightHealth playerHealth;

    [Header("Heart Images")]
    [SerializeField] private Image[] hearts;

    [Header("Heart Sprites")]
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.HealthChanged += UpdateHearts;
        }
    }

    private void Start()
    {
        if (playerHealth != null)
        {
            UpdateHearts(playerHealth.CurrentHealth);
        }
        else
        {
            Debug.LogWarning(
                "KnightHeartUI: KnightHealth is not assigned!"
            );
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.HealthChanged -= UpdateHearts;
        }
    }

    private void UpdateHearts(int currentHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
            {
                hearts[i].sprite =
                    i < currentHealth
                    ? fullHeart
                    : emptyHeart;
            }
        }
    }
}
