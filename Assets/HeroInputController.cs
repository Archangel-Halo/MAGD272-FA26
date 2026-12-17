using UnityEngine;

[RequireComponent(typeof(PlatformerMovement))]
public class HeroInputController : MonoBehaviour
{
    private PlatformerMovement movement;

    private void Awake()
    {
        movement = GetComponent<PlatformerMovement>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        movement.Move(new Vector2(horizontal, 0f));
    }
}
