
using System.Collections;
using UnityEngine;

public class KingdomRuneObjective : MonoBehaviour
{
    [Header("Rune Appearance")]
    [SerializeField]
    private GameObject runeObject;

    [Tooltip("Delay after guardian defeat before rune appears")]
    [SerializeField]
    private float runeRevealDelay = 0.8f;

    private bool guardianDefeated = false;
    private bool runeCollected = false;

    public bool GuardianIsDefeated => guardianDefeated;
    public bool RuneIsCollected => runeCollected;

    public bool CanCollectRune =>
        guardianDefeated && !runeCollected;

    private void Awake()
    {
        guardianDefeated = false;
        runeCollected = false;

        // Hide the rune when the level begins.
        if (runeObject != null)
        {
            runeObject.SetActive(false);
        }
    }

    public void OnGuardianDefeated()
    {
        if (guardianDefeated)
            return;

        guardianDefeated = true;

        Debug.Log("Rune Guardian defeated!");

        if (runeObject != null)
        {
            StartCoroutine(RevealRune());
        }
        else
        {
            Debug.LogError(
                "Rune Objective: No rune object assigned!"
            );
        }
    }

    private IEnumerator RevealRune()
    {
        // Let the guardian's death animation finish.
        yield return new WaitForSeconds(
            Mathf.Max(0f, runeRevealDelay)
        );

        runeObject.SetActive(true);

        Debug.Log(
            "Rune of Courage appeared! Press E to collect."
        );
    }

    public bool TryCollectRune()
    {
        if (!CanCollectRune)
            return false;

        runeCollected = true;

        Debug.Log("Rune of Courage collected!");

        return true;
    }
}
