using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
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
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Item") && Keyboard.current.eKey.wasPressedThisFrame) 
        {
            Item item = collision.GetComponent<Item>();
            if (item != null)
            {
                bool itemAdded = hotbarController.AddItem(collision.gameObject);
                if (itemAdded)
                {
                    Destroy(collision.gameObject);
                }
            }
        }
    }
}


