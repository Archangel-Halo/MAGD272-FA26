using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class functionDemo : MonoBehaviour
{

    public int numberOne = 13;
    public int numberTwo = 7;
    //
    public float speed = 0.5f;

    public void moveTransform()
    {
        transform.position = new Vector2(transform.position.x + 1, transform.position.y);
    }

    public void changeScale()
    {
        transform.localScale = new Vector3(transform.localScale.x + speed, transform.localScale.y, transform.localScale.z);
    }
    public int addNumbers(int addendOne, int addendTwo)
    {
        int sum = addendOne + addendTwo;
        return sum;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(addNumbers(numberOne, numberTwo));
    }

    // Update is called once per frame
    void Update()
    {
        numberOne = addNumbers(numberOne, numberTwo);
        print(numberOne);

        moveTransform();
        changeScale();

    }
}
