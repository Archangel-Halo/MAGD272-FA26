using System;
using UnityEngine;

public class demoScript : MonoBehaviour
{
    int numLives = 3;
    //declare and initialize a floating point number
    float energy = 0.3f;

    //declare and initialize a string
    string message = "Hello!";
    
    void Start()
    {
        print(numLives);
        //add one extra life to the variable and print the value of variable
        numLives = numLives + 1;

        print(numLives);
        print(energy);
        energy = energy + 1.5f;
        print(energy);
        print(message);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
