using UnityEngine;

public class collisionDemo : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D coll)
    {
        print("Collision2D" + coll.gameObject.name);

        //turn player object red
        if (coll.gameObject.CompareTag("Player"))
        {
            coll.gameObject.GetComponent<SpriteRenderer>().color = Color.red;
        }
    }

    void OnCollisionExit2D(Collision2D coll)
    {
        print("Collision2D Exit " + coll.gameObject.name);

        //turn player object white
        if (coll.gameObject.CompareTag("Player"))
        {
            coll.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        }
    }

}
