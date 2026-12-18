
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class KingdomFinalBeacon : MonoBehaviour
{
    [Header("Interaction Prompts")]
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject lockedPrompt;

    [Header("Beacon Activation")]
    [SerializeField] private GameObject placedRuneVisual;
    [SerializeField] private float victoryDelay = 1f;

    [Header("Victory Screen")]
    [SerializeField] private GameObject victoryPanel;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip activationSound;

    [Header("Level Timer")]
    [SerializeField] private KingdomLevelTimer levelTimer;

    private bool guardianDefeated = false;
    private bool beaconActivated = false;
    private bool victoryScreenVisible = false;

    private readonly HashSet<Collider2D> playerColliders =
        new HashSet<Collider2D>();

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;

        guardianDefeated = false;
        beaconActivated = false;
        victoryScreenVisible = false;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (lockedPrompt != null)
            lockedPrompt.SetActive(false);

        if (placedRuneVisual != null)
            placedRuneVisual.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (beaconActivated)
        {
            // Allow R to restart from the victory screen.
            if (victoryScreenVisible &&
                keyboard != null &&
                keyboard.rKey.wasPressedThisFrame)
            {
                RestartLevel();
            }

            return;
        }

        // Don't accept input during Game Over or pauses.
        if (Time.timeScale <= 0f)
            return;

        if (!guardianDefeated || playerColliders.Count == 0)
            return;

        if (keyboard != null &&
            keyboard.eKey.wasPressedThisFrame)
        {
            StartCoroutine(ActivateBeacon());
        }
    }

    // Connect this method to the final guardian's
    // KingdomEnemyHealth OnDefeated UnityEvent.
    public void OnGuardianDefeated()
    {
        if (guardianDefeated || beaconActivated)
            return;

        guardianDefeated = true;

        Debug.Log(
            "Final Rune Guardian defeated! " +
            "The beacon pedestal is now interactable."
        );

        RefreshPrompts();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        KnightHealth player =
            other.GetComponentInParent<KnightHealth>();

        if (player == null || beaconActivated)
            return;

        playerColliders.Add(other);
        RefreshPrompts();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        playerColliders.Remove(other);
        RefreshPrompts();
    }

    private void RefreshPrompts()
    {
        bool playerNearby = playerColliders.Count > 0;

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(
                playerNearby &&
                guardianDefeated &&
                !beaconActivated
            );
        }

        if (lockedPrompt != null)
        {
            lockedPrompt.SetActive(
                playerNearby &&
                !guardianDefeated &&
                !beaconActivated
            );
        }
    }

    private IEnumerator ActivateBeacon()
    {
        if (beaconActivated || !guardianDefeated)
            yield break;

        beaconActivated = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (lockedPrompt != null)
            lockedPrompt.SetActive(false);

        // The player places the rune on the pedestal.
        if (placedRuneVisual != null)
            placedRuneVisual.SetActive(true);

        // Prevent time from expiring during the victory.
        if (levelTimer == null)
        {
            levelTimer =
                FindFirstObjectByType<KingdomLevelTimer>();
        }

        if (levelTimer != null)
            levelTimer.StopTimer();

        // Play the beacon activation sound.
        if (audioSource != null &&
            activationSound != null)
        {
            audioSource.PlayOneShot(activationSound);
        }

        Debug.Log(
            "BEACON RESTORED! THE KINGDOM IS SAVED!"
        );

        // Freeze gameplay immediately.
        Time.timeScale = 0f;

        // Use real time because the game is paused.
        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, victoryDelay)
        );

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        victoryScreenVisible = true;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    private void OnDestroy()
    {
        // Restore normal time if this scene is unloaded
        // after a victory.
        if (beaconActivated && Time.timeScale == 0f)
        {
            Time.timeScale = 1f;
        }
    }
}
