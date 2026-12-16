using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PickUpItemsExpirmeent : MonoBehaviour
{
    private HotbarController hotbarController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hotbarController = Object.FindAnyObjectByType<HotbarController>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (CompareTag("Item"))
            {
                    bool itemAdded = hotbarController.AddItem(gameObject);
                    if (itemAdded)
                    {
                        Destroy(gameObject);
                    }
                    
            }     
        }
    }
}
