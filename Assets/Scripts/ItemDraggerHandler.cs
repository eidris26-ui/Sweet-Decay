using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDraggerHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent; // Saves The Original Parent Above Other Canvas
        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position; // This Follows The Mouse
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true; // Enables raycasts
        canvasGroup.alpha = 1f;

        Slots dropSlot = eventData.pointerEnter?.GetComponent<Slots>();
        if (dropSlot == null)
        {
            GameObject dropItem = eventData.pointerEnter;
            if (dropItem != null)
            {
                dropSlot = dropItem.GetComponentInParent<Slots>();
            }
        }

        Slots originalSlot = originalParent.GetComponent<Slots>();

        if (dropSlot != null)
        {
            if (dropSlot.currentItem != null)
            {
                // If There's An Item In A Slot It Will Swap The Two Items
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                originalSlot.currentItem = dropSlot.currentItem;
                dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }
            else
            {
                originalSlot.currentItem = null;
            }

            transform.SetParent(dropSlot.transform);
            dropSlot.currentItem = gameObject;
        }
        else
        {
            if (!IsWithinInventory(eventData.position))
            {

            }
            else
            {
                transform.SetParent(originalParent); // If There Is No Slot For The Item To Be Dropped To It Will Snap It Back To It's Original Slot Which Is It's Original Parent
            }
        }

        GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Sends Item To Center
    }

    bool IsWithinInventory(Vector2 mousePosition)
    {
        RectTransform hotbarRect = originalParent.parent.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(hotbarRect, mousePosition);
    }

    void DropItem(Slots originalSlot)
    {
        originalSlot.currentItem = null;

        Transform tempTableTransform = GameObject.FindGameObjectWithTag("Table")?.transform;





    }





    
}
