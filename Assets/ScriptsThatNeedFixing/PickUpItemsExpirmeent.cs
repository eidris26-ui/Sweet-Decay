using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PickUpItemsExpirmeent : MonoBehaviour
{
    private HotbarController hotbarController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hotbarController = Object.FindAnyObjectByType<HotbarController>();
        GetComponent<Rigidbody>().sleepThreshold = 0f;
    }
    private void OnTriggerStay(Collider collision)
    {
        if (collision.CompareTag("Item") && Input.GetKeyDown(KeyCode.E))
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


