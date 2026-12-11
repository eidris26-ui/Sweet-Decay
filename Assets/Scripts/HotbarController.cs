using System.Collections;
using System.Collections.Generic;
using Unity.Android.Types;
using UnityEngine;

public class HotbarController : MonoBehaviour
{
    public GameObject hotbarPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < slotCount; i++)
        {
            Slots slot = Instantiate(slotPrefab, hotbarPanel.transform).GetComponent<Slots>();
            if (i < itemPrefab.Length)
            {
                GameObject item = Instantiate(itemPrefab[i], slot.transform);
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = item;
            }
        }
    }
    
    public bool AddItem(GameObject itemPrefab)
    {
        foreach(Transform slotTransform in hotbarPanel.transform)
        {
            Slots slot = slotTransform.GetComponent<Slots>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(itemPrefab, slotTransform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = newItem;
                return true;
            }
        }

        Debug.Log("Your Carrying Too Many ORders!");
        return false;
    }
     
}
