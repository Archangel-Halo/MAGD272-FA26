using UnityEngine;

public class enemyHealthDemo : MonoBehaviour
{

    //health value
    public float health = 100;

    //damage value
    public float damage = 25;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            health -= damage;

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
