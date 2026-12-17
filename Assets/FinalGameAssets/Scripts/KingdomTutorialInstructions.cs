
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class KingdomTutorialInstructions : MonoBehaviour
{
    [Header("Tutorial UI")]
    [SerializeField] private GameObject instructionPanel;

    private bool tutorialAreaCompleted = false;

    private void Start()
    {
        // Show the instructions at the beginning.
        if (instructionPanel != null)
        {
            instructionPanel.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Only respond to the player's collider.
        KnightHealth player =
            other.GetComponentInParent<KnightHealth>();

        if (player == null || tutorialAreaCompleted)
            return;

        tutorialAreaCompleted = true;

        // Hide the instruction panel permanently
        // for the remainder of this level attempt.
        if (instructionPanel != null)
        {
            instructionPanel.SetActive(false);
        }

        Debug.Log("Tutorial starting area completed!");
    }
}
