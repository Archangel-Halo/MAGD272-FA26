using UnityEngine;

public class playerHealthDemo : MonoBehaviour
{

    //health value
    public float health = 100;

    //damage value
    public float damage = 25;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            health -= damage;

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            health = health - (damage / 2.0f);

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
