
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponInventoryUI : MonoBehaviour
{
    [Header("Quan ly")]
    public WeaponInventory inventory;
    public WeaponOrbitManager weaponOrbitManager;
    public ShopManager shopManager;
    public GoldManager goldManager;
    public PlayerItemEffects playerItemEffects;
    public PlayerMovement playerMovement;

    [Header("Giao dien")]
    public GameObject inventoryPanel;
    public Transform content;
    public GameObject weaponSlotPrefab;
    public GameObject openInventoryButton;

    [Header("Bay rung")]
    public GameObject trapPrefab;
    public int minTrapsPerUse = 1;
    public int maxTrapsPerUse = 3;

    void Start()
    {
        if (inventory == null)
            inventory = FindObjectOfType<WeaponInventory>();

        if (weaponOrbitManager == null)
            weaponOrbitManager = FindObjectOfType<WeaponOrbitManager>();

        if (shopManager == null)
            shopManager = FindObjectOfType<ShopManager>();

        if (goldManager == null)
            goldManager = FindObjectOfType<GoldManager>();

        if (playerItemEffects == null)
            playerItemEffects = FindObjectOfType<PlayerItemEffects>();

        if (playerMovement == null)
            playerMovement = FindObjectOfType<PlayerMovement>();

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);

        if (openInventoryButton != null)
            openInventoryButton.SetActive(true);
    }

    public void ToggleInventory()
    {
        if (inventoryPanel == null)
            return;

        bool isOpening = !inventoryPanel.activeSelf;

        inventoryPanel.SetActive(isOpening);

        if (openInventoryButton != null)
            openInventoryButton.SetActive(!isOpening);

        if (isOpening)
            RefreshInventory();
    }

    public void RefreshInventory()
    {
        if (inventory == null || content == null || weaponSlotPrefab == null)
            return;

        foreach (Transform child in content)
            Destroy(child.gameObject);

        // Hien thi vu khi
        for (int i = 0; i < inventory.weapons.Count; i++)
        {
            OwnedWeapon weapon = inventory.weapons[i];

            GameObject slot = Instantiate(weaponSlotPrefab, content);

            SetText(slot, "WeaponNameText", GetWeaponName(weapon.itemId));
            SetText(slot, "StarText", weapon.starLevel + " sao");
            SetText(slot, "StatusText",
                weapon.equipped ? "Dang trang bi" : "Chua trang bi");
            SetText(slot, "BuffText", GetBuffText(weapon));

            SetIcon(slot, GetWeaponSprite(weapon.itemId, weapon.starLevel));

            int index = i;

            SetButton(slot, "ActionButton",
                weapon.equipped ? "THAO" : "TRANG BI",
                () => ChangeEquipment(index));

            SetButton(slot, "SellButton", "BAN",
                () => SellWeapon(index));
        }

        // Hien thi trang bi va vat pham tieu hao
        for (int i = 0; i < inventory.items.Count; i++)
        {
            OwnedInventoryItem ownedItem = inventory.items[i];

            ShopItem shopItem = FindShopItem(ownedItem.itemId);

            GameObject slot = Instantiate(weaponSlotPrefab, content);

            string itemName = shopItem != null
                ? shopItem.itemName
                : ownedItem.itemId;

            string description = shopItem != null
                ? shopItem.description
                : "";

            Sprite icon = shopItem != null ? shopItem.icon : null;

            SetText(slot, "WeaponNameText", itemName);
            SetText(slot, "StarText", "So luong: " + ownedItem.quantity);
            SetText(slot, "BuffText", description);
            SetIcon(slot, icon);

            int index = i;

            if (shopItem == null)
            {
                SetText(slot, "StatusText", "Khong tim thay vat pham");
                SetButton(slot, "ActionButton", "KHONG CO", null);
            }
            else if (shopItem.itemType == ShopItemType.Equipment)
            {
                SetText(slot, "StatusText",
                    ownedItem.equipped ? "Dang su dung" : "Chua su dung");

                SetButton(slot, "ActionButton",
                    ownedItem.equipped ? "BO DUNG" : "DUNG",
                    () => ChangeItemEquipment(index));
            }
            else if (shopItem.itemType == ShopItemType.Consumable)
            {
                SetText(slot, "StatusText", "Vat pham dung mot lan");

                SetButton(slot, "ActionButton", "DUNG",
                    () => UseConsumable(index));
            }
            else
            {
                SetText(slot, "StatusText", "Vat pham");
                SetButton(slot, "ActionButton", "KHONG CO", null);
            }

            SetButton(slot, "SellButton", "BAN",
                () => SellItem(index));
        }
    }

    void SetText(GameObject slot, string objectName, string value)
    {
        Transform target = FindChild(slot.transform, objectName);

        if (target == null)
            return;

        TMP_Text text = target.GetComponent<TMP_Text>();

        if (text != null)
            text.text = value;
    }

    void SetIcon(GameObject slot, Sprite sprite)
    {
        Transform target = FindChild(slot.transform, "WeaponIcon");

        if (target == null)
            return;

        Image icon = target.GetComponent<Image>();

        if (icon != null)
        {
            icon.sprite = sprite;
            icon.preserveAspect = true;
            icon.enabled = sprite != null;
        }
    }

    Transform FindChild(Transform parent, string objectName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == objectName)
                return child;

            Transform result = FindChild(child, objectName);

            if (result != null)
                return result;
        }

        return null;
    }

    void SetButton(GameObject slot, string buttonName,
        string buttonText, UnityEngine.Events.UnityAction action)
    {
        Transform target = FindChild(slot.transform, buttonName);

        if (target == null)
            return;

        Button button = target.GetComponent<Button>();

        if (button == null)
            return;

        TMP_Text text = button.GetComponentInChildren<TMP_Text>();

        if (text != null)
            text.text = buttonText;

        button.onClick.RemoveAllListeners();

        button.interactable = action != null;

        if (action != null)
            button.onClick.AddListener(action);
    }

    ShopItem FindShopItem(string id)
    {
        if (shopManager == null || shopManager.allItems == null)
            return null;

        return shopManager.allItems.Find(item =>
            item != null && item.itemId == id);
    }

    Sprite GetWeaponSprite(string id, int starLevel)
    {
        if (shopManager == null || shopManager.allItems == null)
            return null;

        foreach (ShopItem item in shopManager.allItems)
        {
            if (item != null &&
                item.itemId == id &&
                item.starLevel == starLevel)
                return item.icon;
        }

        return null;
    }

    string GetBuffText(OwnedWeapon weapon)
    {
        if (weapon.starLevel <= 0)
            return "Chua co buff";

        int percent = weapon.starLevel * 20;

        if (weapon.itemId == "sword")
            return "+" + percent + "% Toc danh";

        return "+" + percent + "% Toc ban";
    }

    string GetWeaponName(string id)
    {
        switch (id)
        {
            case "sword": return "Kiem";
            case "staff": return "Truong";
            case "gun": return "Sung";
            default: return id;
        }
    }

    void ChangeEquipment(int index)
    {
        if (inventory == null || weaponOrbitManager == null ||
            index < 0 || index >= inventory.weapons.Count)
            return;

        OwnedWeapon weapon = inventory.weapons[index];

        bool success = weaponOrbitManager.SetWeaponEquipped(
            weapon, !weapon.equipped);

        if (!success)
        {
            Debug.Log("Khong the thay doi trang bi vu khi!");
            return;
        }

        RefreshInventory();
    }

    void ChangeItemEquipment(int index)
    {
        if (inventory == null || playerItemEffects == null ||
            index < 0 || index >= inventory.items.Count)
            return;

        OwnedInventoryItem ownedItem = inventory.items[index];
        ShopItem shopItem = FindShopItem(ownedItem.itemId);

        if (shopItem == null)
            return;

        if (ownedItem.equipped)
        {
            if (inventory.UnequipItem(ownedItem.itemId))
            {
                playerItemEffects.RemoveEquipmentEffect(shopItem);
            }
        }
        else
        {
            if (inventory.EquipItem(ownedItem.itemId))
            {
                playerItemEffects.AddEquipmentEffect(shopItem);
            }
            else
            {
                Debug.Log("Da dat gioi han 3 mon trang bi!");
            }
        }

        RefreshInventory();
    }

    void UseConsumable(int index)
    {
        if (inventory == null ||
            index < 0 || index >= inventory.items.Count)
            return;

        OwnedInventoryItem ownedItem = inventory.items[index];
        ShopItem shopItem = FindShopItem(ownedItem.itemId);

        if (shopItem == null ||
            shopItem.itemType != ShopItemType.Consumable)
            return;

        if (ownedItem.itemId == "trap")
        {
            if (trapPrefab == null)
            {
                Debug.LogWarning("Chua gan Trap Prefab!");
                return;
            }

            int amount = Random.Range(
                minTrapsPerUse,
                maxTrapsPerUse + 1
            );

            for (int i = 0; i < amount; i++)
            {
                Vector2 position = GetRandomMapPosition();

                Instantiate(
                    trapPrefab,
                    position,
                    Quaternion.identity
                );
            }

            inventory.RemoveItem(ownedItem.itemId, 1);

            RefreshInventory();

            Debug.Log("Da su dung 1 Bay rung!");
        }
    }

    Vector2 GetRandomMapPosition()
    {
        Vector2 min = new Vector2(-7.5f, -4.5f);
        Vector2 max = new Vector2(7.5f, 4.5f);

        if (playerMovement != null)
        {
            min = playerMovement.minBounds;
            max = playerMovement.maxBounds;
        }

        return new Vector2(
            Random.Range(min.x, max.x),
            Random.Range(min.y, max.y)
        );
    }

    void SellWeapon(int index)
    {
        if (inventory == null || weaponOrbitManager == null ||
            goldManager == null ||
            index < 0 || index >= inventory.weapons.Count)
            return;

        OwnedWeapon weapon = inventory.weapons[index];

        int refund = GetSellRefund(weapon.itemId, weapon.starLevel);

        if (refund <= 0)
        {
            Debug.Log("Khong tim thay gia vu khi!");
            return;
        }

        if (weapon.equipped)
        {
            bool success = weaponOrbitManager.SetWeaponEquipped(
                weapon, false);

            if (!success)
                return;
        }

        weaponOrbitManager.RemoveOwnedWeapon(weapon);
        inventory.weapons.Remove(weapon);
        goldManager.AddGold(refund);

        RefreshInventory();
    }

    void SellItem(int index)
    {
        if (inventory == null || goldManager == null ||
            index < 0 || index >= inventory.items.Count)
            return;

        OwnedInventoryItem ownedItem = inventory.items[index];
        ShopItem shopItem = FindShopItem(ownedItem.itemId);

        if (shopItem == null)
            return;

        int refund = Mathf.Max(0, shopItem.price - 1);

        if (ownedItem.equipped)
        {
            if (playerItemEffects == null)
                return;

            playerItemEffects.RemoveEquipmentEffect(shopItem);
            inventory.UnequipItem(ownedItem.itemId);
        }

        if (!inventory.RemoveItem(ownedItem.itemId, 1))
            return;

        goldManager.AddGold(refund);

        RefreshInventory();

        Debug.Log("Da ban vat pham, nhan lai " + refund + " vang.");
    }

    int GetSellRefund(string id, int starLevel)
    {
        if (shopManager == null || shopManager.allItems == null)
            return 0;

        foreach (ShopItem item in shopManager.allItems)
        {
            if (item != null &&
                item.itemId == id &&
                item.starLevel == starLevel)
                return Mathf.Max(0, item.price - 1);
        }

        return 0;
    }
}
