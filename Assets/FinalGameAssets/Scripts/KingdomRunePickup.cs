
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class KingdomRunePickup : MonoBehaviour
{
    [Header("Objective")]
    [SerializeField]
    private KingdomRuneObjective objective;

    [Header("UI")]
    [SerializeField]
    private GameObject interactionPrompt;

    [Header("Sound")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip pickupSound;

    [Header("Rune Floating")]
    [SerializeField]
    private float floatHeight = 0.12f;

    [SerializeField]
    private float floatSpeed = 2f;

    private KnightHealth playerNearby;
    private SpriteRenderer runeRenderer;
    private BoxCollider2D runeCollider;
    private Vector3 startingPosition;
    private bool collected;

    private void Awake()
    {
        runeRenderer = GetComponent<SpriteRenderer>();
        runeCollider = GetComponent<BoxCollider2D>();

        runeCollider.isTrigger = true;

        startingPosition = transform.localPosition;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    private void Update()
    {
        if (collected)
            return;

        // Gently float the rune.
        Vector3 pos = startingPosition;

        pos.y += Mathf.Sin(
            Time.time * floatSpeed
        ) * floatHeight;

        transform.localPosition = pos;

        if (playerNearby == null || objective == null)
            return;

        if (Time.timeScale <= 0f)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null &&
            keyboard.eKey.wasPressedThisFrame)
        {
            CollectRune();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        KnightHealth player =
            other.GetComponentInParent<KnightHealth>();

        if (player == null || collected)
            return;

        playerNearby = player;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        KnightHealth player =
            other.GetComponentInParent<KnightHealth>();

        if (player == null || player != playerNearby)
            return;

        playerNearby = null;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    private void CollectRune()
    {
        if (!objective.TryCollectRune())
            return;

        collected = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        // Hide rune and disable collection collider.
        runeRenderer.enabled = false;
        runeCollider.enabled = false;

        // Play collection sound.
        if (audioSource != null && pickupSound != null)
        {
            audioSource.PlayOneShot(pickupSound);
        }

        Debug.Log("Rune of Courage acquired!");
    }
}
