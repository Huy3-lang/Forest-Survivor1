
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class OwnedWeapon
{
    public string itemId;
    public int starLevel;
    public bool equipped;
}

[System.Serializable]
public class OwnedInventoryItem
{
    public string itemId;
    public int quantity;
    public bool equipped;
}

public class WeaponInventory : MonoBehaviour
{
    [Header("Danh sach vu khi")]
    public List<OwnedWeapon> weapons = new List<OwnedWeapon>();

    [Header("Danh sach vat pham")]
    public List<OwnedInventoryItem> items = new List<OwnedInventoryItem>();

    [Header("Gioi han")]
    public int MaxWeapons = 7;
    public int MaxEquippedWeapons = 7;
    public int MaxItemTypes = 20;

    [Header("Gioi han trang bi")]
    public int MaxEquippedItems = 3;

    [Header("Cap sao da mo khoa")]
    [Range(0, 3)]
    public int highestUnlockedStar = 0;

    // =========================
    // VU KHI
    // =========================

    public bool AddWeapon(string id, int star)
    {
        if (string.IsNullOrEmpty(id))
            return false;

        if (weapons.Count >= MaxWeapons)
            return false;

        if (star < 0 || star > 3)
            return false;

        weapons.Add(new OwnedWeapon
        {
            itemId = id,
            starLevel = star,
            equipped = false
        });

        return true;
    }

    public int CountWeapons()
    {
        return weapons.Count;
    }

    public int CountSameWeapon(string id, int star)
    {
        return weapons.FindAll(w =>
            w.itemId == id && w.starLevel == star).Count;
    }

    public bool HasWeapon(string id, int star)
    {
        return weapons.Exists(w =>
            w.itemId == id && w.starLevel == star);
    }

    public int CountEquippedWeapons()
    {
        return weapons.FindAll(w => w.equipped).Count;
    }

    public bool EquipWeapon(int index)
    {
        if (index < 0 || index >= weapons.Count)
            return false;

        OwnedWeapon weapon = weapons[index];

        if (weapon.equipped)
            return false;

        if (CountEquippedWeapons() >= MaxEquippedWeapons)
            return false;

        weapon.equipped = true;
        return true;
    }

    public bool UnequipWeapon(int index)
    {
        if (index < 0 || index >= weapons.Count)
            return false;

        if (!weapons[index].equipped)
            return false;

        weapons[index].equipped = false;
        return true;
    }

    public bool UpgradeWeapon(string id, int star)
    {
        if (star < 0 || star >= 3)
            return false;

        List<OwnedWeapon> sameWeapons = weapons.FindAll(w =>
            w.itemId == id && w.starLevel == star);

        if (sameWeapons.Count < 2)
            return false;

        bool shouldEquip = sameWeapons[0].equipped ||
                           sameWeapons[1].equipped;

        int equippedAfterMerge = CountEquippedWeapons();

        if (sameWeapons[0].equipped)
            equippedAfterMerge--;

        if (sameWeapons[1].equipped)
            equippedAfterMerge--;

        if (shouldEquip && equippedAfterMerge >= MaxEquippedWeapons)
            return false;

        weapons.Remove(sameWeapons[0]);
        weapons.Remove(sameWeapons[1]);

        weapons.Add(new OwnedWeapon
        {
            itemId = id,
            starLevel = star + 1,
            equipped = shouldEquip
        });

        if (star + 1 > highestUnlockedStar)
            highestUnlockedStar = star + 1;

        return true;
    }

    public int GetHighestUnlockedStar()
    {
        return highestUnlockedStar;
    }

    // =========================
    // VAT PHAM
    // =========================

    public bool AddItem(string id, int amount = 1)
    {
        if (string.IsNullOrEmpty(id) || amount <= 0)
            return false;

        OwnedInventoryItem existing =
            items.Find(item => item.itemId == id);

        if (existing != null)
        {
            existing.quantity += amount;
            return true;
        }

        if (items.Count >= MaxItemTypes)
            return false;

        items.Add(new OwnedInventoryItem
        {
            itemId = id,
            quantity = amount,
            equipped = false
        });

        return true;
    }

    public bool RemoveItem(string id, int amount = 1)
    {
        if (string.IsNullOrEmpty(id) || amount <= 0)
            return false;

        OwnedInventoryItem existing =
            items.Find(item => item.itemId == id);

        if (existing == null || existing.quantity < amount)
            return false;

        existing.quantity -= amount;

        if (existing.quantity <= 0)
            items.Remove(existing);

        return true;
    }

    public int GetItemQuantity(string id)
    {
        OwnedInventoryItem existing =
            items.Find(item => item.itemId == id);

        return existing != null ? existing.quantity : 0;
    }

    public int CountEquippedItems()
    {
        return items.FindAll(item => item.equipped).Count;
    }

    public bool EquipItem(string id)
    {
        OwnedInventoryItem item =
            items.Find(x => x.itemId == id);

        if (item == null || item.quantity <= 0)
            return false;

        if (item.equipped)
            return false;

        if (CountEquippedItems() >= MaxEquippedItems)
            return false;

        item.equipped = true;
        return true;
    }

    public bool UnequipItem(string id)
    {
        OwnedInventoryItem item =
            items.Find(x => x.itemId == id);

        if (item == null || !item.equipped)
            return false;

        item.equipped = false;
        return true;
    }
}
