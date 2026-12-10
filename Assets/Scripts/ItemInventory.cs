
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class OwnedItem
{
    public string itemId;
    public int quantity;
}

public class ItemInventory : MonoBehaviour
{
    [Header("Danh sach vat pham")]
    public List<OwnedItem> items = new List<OwnedItem>();

    [Header("Gioi han")]
    public int maxItemTypes = 20;

    public bool AddItem(string id, int amount = 1)
    {
        if (string.IsNullOrEmpty(id) || amount <= 0)
            return false;

        OwnedItem existing = items.Find(
            item => item.itemId == id
        );

        if (existing != null)
        {
            existing.quantity += amount;
            return true;
        }

        if (items.Count >= maxItemTypes)
            return false;

        items.Add(new OwnedItem
        {
            itemId = id,
            quantity = amount
        });

        return true;
    }

    public bool RemoveItem(string id, int amount = 1)
    {
        if (string.IsNullOrEmpty(id) || amount <= 0)
            return false;

        OwnedItem existing = items.Find(
            item => item.itemId == id
        );

        if (existing == null || existing.quantity < amount)
            return false;

        existing.quantity -= amount;

        if (existing.quantity <= 0)
            items.Remove(existing);

        return true;
    }

    public int GetQuantity(string id)
    {
        OwnedItem existing = items.Find(
            item => item.itemId == id
        );

        return existing != null ? existing.quantity : 0;
    }
}
