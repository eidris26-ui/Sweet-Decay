using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CorrectOrder : MonoBehaviour
{
    public static int orderValue = 1234567; // Each Position Represents A Dessert/Drink
    public static int plateValue = 0000000; // Plate Value Should Match Order Value
    public int foodValue;

    void Start()
    {
        plateValue += foodValue;
    }

    // Update is called once per frame
    void Update()
    {
        if (orderValue == plateValue)
        { 
           Debug.Log("Correct");
        }
    }
}
