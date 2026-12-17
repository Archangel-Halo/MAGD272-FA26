
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class KingdomLevelExit : MonoBehaviour
{
    [Header("Scene Transition")]
    [SerializeField]
    private string nextSceneName = "TLBLevel2";

    [SerializeField]
    private float transitionDelay = 1.5f;

    [Header("Interaction UI")]
    [SerializeField]
    private GameObject interactionPrompt;

    [Header("Rune Requirement")]
    [SerializeField]
    private bool requiresRune = false;

    [SerializeField]
    private KingdomRuneObjective runeObjective;

    [SerializeField]
    private GameObject runeRequiredPrompt;

    [Header("Audio")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip activationSound;

    [Header("Timer")]
    [SerializeField]
    private KingdomLevelTimer levelTimer;

    private KnightHealth playerInZone;
    private bool isTransitioning = false;

    private void Start()
    {
        HidePrompts();

        if (requiresRune && runeObjective == null)
        {
            Debug.LogError(
                "FinishZone requires a rune, but " +
                "Rune Objective is not assigned!",
                this
            );
        }
    }

    private void Update()
    {
        if (playerInZone == null || isTransitioning)
            return;

        if (Time.timeScale <= 0f)
            return;

        RefreshPrompts();

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null ||
            !keyboard.eKey.wasPressedThisFrame)
            return;

        if (!CanExit())
        {
            Debug.Log(
                "Exit locked! Rune of Courage required."
            );
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(
            nextSceneName))
        {
            Debug.LogError(
                "Scene not found in Build Profiles: " +
                nextSceneName
            );
            return;
        }

        StartCoroutine(ActivateExit());
    }

    private bool CanExit()
    {
        if (!requiresRune)
            return true;

        return runeObjective != null &&
               runeObjective.RuneIsCollected;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        KnightHealth player =
            other.GetComponentInParent<KnightHealth>();

        if (player == null || isTransitioning)
            return;

        playerInZone = player;
        RefreshPrompts();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        KnightHealth player =
            other.GetComponentInParent<KnightHealth>();

        if (player == null || player != playerInZone)
            return;

        playerInZone = null;
        HidePrompts();
    }

    private void RefreshPrompts()
    {
        bool unlocked = CanExit();

        if (interactionPrompt != null)
            interactionPrompt.SetActive(unlocked);

        if (runeRequiredPrompt != null)
            runeRequiredPrompt.SetActive(!unlocked);
    }

    private void HidePrompts()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (runeRequiredPrompt != null)
            runeRequiredPrompt.SetActive(false);
    }

    private IEnumerator ActivateExit()
    {
        isTransitioning = true;

        HidePrompts();

        if (levelTimer == null)
        {
            levelTimer =
                FindFirstObjectByType<KingdomLevelTimer>();
        }

        if (levelTimer != null)
            levelTimer.StopTimer();

        if (audioSource != null &&
            activationSound != null)
        {
            audioSource.PlayOneShot(activationSound);
        }

        Debug.Log("Level completed!");

        yield return new WaitForSeconds(
            transitionDelay
        );

        SceneManager.LoadScene(nextSceneName);
    }
}
