using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarKeys : MonoBehaviour
{


    public GameObject HotbarPanel;
    public GameObject slotPrefab;
    public int slotCount = 3; // 1 To 3 On Keyboard
 
    private Key[] hotbarKeys;
    private void Awake()
    {
        hotbarKeys = new Key[slotCount];
       // for (int i = 0; < slotCount; i++)
        {
           // hotbarKeys[i] = i < 2 ? (Key)((int)Key.Digit1 + i) : Key.Digit0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //for (int i = 0; < slotCount; i++)
        {
           // if (Keyboard.current[hotbarKeys[i]].wasPressedThisFrame)
            {

            }
        }
    }

    void UseItemInSlot(int index)
    {
       // Slots slot = HotbarPanel.transform.Getchild(index).Getcomponent<Slots>();
       // if(slot.currentItem !+ null)
        {
           // ItemDraggerHandler item = slot.currentItem.GetComponent<Item>();
           // item.UseItem() 
        }
    }
 

}
