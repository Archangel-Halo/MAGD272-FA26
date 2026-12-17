using UnityEngine;

public class spriteSwapperDemo : MonoBehaviour
{
    // new sprite to swap to
    public Sprite newSprite;

    void OnCollisionEnter2D(Collision2D collision)
    {
        collision.gameObject.GetComponent<SpriteRenderer>().sprite = newSprite;
    }
}
