using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{
    private HotbarController hotbarController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hotbarController = Object.FindAnyObjectByType<HotbarController>();
    }
    private void OnTriggerEnter(Collider collision)
    {
            if (collision.CompareTag("Item"))
            {
                Item item = collision.GetComponent<Item>(); // Gets Script From Item 
                if (item != null) // Checks If Item Is Not Gone Or Smth </3
                {
                    bool itemAdded = hotbarController.AddItem(collision.gameObject); // Adds Item To Hotbar
                    if (itemAdded)
                    {
                        Destroy(collision.gameObject);
                    }
                }
            }
    }
}
