using System;
using System.Collections;
using System.Collections.Generic;
using Inventory.Model;
using UnityEngine;

public class PickUpSystem : MonoBehaviour
{
    [SerializeField] private InventorySO inventoryData;
    private Item currentItem;

    private void Update()
    {
        if (currentItem != null && Input.GetKeyDown(KeyCode.E))
        {
            TryPickUp(currentItem);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Item item))
        {
            currentItem = item;
            item.ShowHint(true); // показать "Нажмите E"
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Item item) && item == currentItem)
        {
            item.ShowHint(false); // убрать надпись
            currentItem = null;
        }
    }

    private void TryPickUp(Item item)
    {
        int remainder = inventoryData.AddItem(item.InventoryItemSlots, item.Quantity);

        if (remainder == 0)
        {
            item.ShowHint(false); // убрать надпись
            item.DestroyItem();   // исчезнуть с анимацией
            currentItem = null;
        }
        else
        {
            item.Quantity = remainder;
        }
    }
}

    /*private void OnTriggerEnter(Collider collision)
    {
        Item item = collision.GetComponent<Item>();
        if (item != null)
        {
            int remainder = inventoryData.AddItem(item.InventoryItemSlots, item.Quantity);
            if (remainder == 0)
                item.DestroyItem();
            else
                item.Quantity = remainder;
        }
    }
}*/
