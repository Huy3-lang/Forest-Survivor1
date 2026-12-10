
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    [Header("Danh sach vat pham")]
    public List<ShopItem> allItems = new List<ShopItem>();

    [Header("4 o vu khi")]
    public Image[] weaponImages;
    public Button[] itemSlots;

    [Header("4 o vat pham")]
    public Image[] equipmentImages;
    public Button[] equipmentSlots;

    [Header("Giao dien")]
    public TMP_Text goldText;
    public TMP_Text messageText;
    public TMP_Text rerollText;

    [Header("Nut doi luot")]
    public Button rerollButton;
    public int maxRerolls = 3;

    [Header("Quan ly vang")]
    public GoldManager goldManager;

    [Header("Kho chung")]
    public WeaponInventory inventory;

    [Header("Quan ly vu khi")]
    public WeaponOrbitManager weaponOrbitManager;
    public GameObject swordPrefab;
    public GameObject staffPrefab;
    public GameObject gunPrefab;

    [Header("Bang lua chon vu khi")]
    public GameObject itemChoicePanel;
    public Button equipButton;
    public Button upgradeButton;
    public Button cancelButton;
    public TMP_Text itemChoiceTitle;

    private int remainingRerolls;
    private int pendingItemIndex = -1;

    private ShopItem[] currentItems = new ShopItem[4];
    private ShopItem[] currentEquipment = new ShopItem[4];

    void Start()
    {
        if (inventory == null)
            inventory = FindObjectOfType<WeaponInventory>();

        if (weaponOrbitManager == null)
            weaponOrbitManager = FindObjectOfType<WeaponOrbitManager>();

        if (goldManager == null)
            goldManager = FindObjectOfType<GoldManager>();

        remainingRerolls = maxRerolls;

        if (itemChoicePanel != null)
            itemChoicePanel.SetActive(false);

        if (itemSlots != null)
        {
            for (int i = 0; i < itemSlots.Length && i < 4; i++)
            {
                int index = i;

                if (itemSlots[i] != null)
                {
                    itemSlots[i].onClick.RemoveAllListeners();
                    itemSlots[i].onClick.AddListener(
                        () => BuyItem(index)
                    );
                }
            }
        }

        if (equipmentSlots != null)
        {
            for (int i = 0; i < equipmentSlots.Length && i < 4; i++)
            {
                int index = i;

                if (equipmentSlots[i] != null)
                {
                    equipmentSlots[i].onClick.RemoveAllListeners();
                    equipmentSlots[i].onClick.AddListener(
                        () => BuyEquipment(index)
                    );
                }
            }
        }

        if (rerollButton != null)
        {
            rerollButton.onClick.RemoveAllListeners();
            rerollButton.onClick.AddListener(Reroll);
        }

        if (equipButton != null)
        {
            equipButton.onClick.RemoveAllListeners();
            equipButton.onClick.AddListener(EquipPendingItem);
        }

        if (upgradeButton != null)
        {
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(UpgradePendingItem);
        }

        if (cancelButton != null)
        {
            cancelButton.onClick.RemoveAllListeners();
            cancelButton.onClick.AddListener(CancelChoice);
        }

        OpenShop();
    }

    public void OpenShop()
    {
        remainingRerolls = maxRerolls;
        pendingItemIndex = -1;

        if (itemChoicePanel != null)
            itemChoicePanel.SetActive(false);

        if (messageText != null)
            messageText.text = "";

        GenerateShop();
        UpdateUI();
    }

    public void GenerateShop()
    {
        GenerateWeaponShop();
        GenerateEquipmentShop();
    }

    // =====================================
    // HANG VU KHI
    // =====================================

    void GenerateWeaponShop()
    {
        for (int i = 0; i < 4; i++)
        {
            currentItems[i] = GetRandomWeapon();

            if (itemSlots == null || i >= itemSlots.Length)
                continue;

            if (itemSlots[i] == null)
                continue;

            SetupShopSlot(
                itemSlots[i],
                weaponImages,
                i,
                currentItems[i],
                true
            );

            itemSlots[i].interactable = currentItems[i] != null;
        }
    }

    ShopItem GetRandomWeapon()
    {
        if (allItems == null || inventory == null)
            return null;

        int unlocked = inventory.highestUnlockedStar;

        List<ShopItem> availableItems = new List<ShopItem>();

        foreach (ShopItem item in allItems)
        {
            if (item == null)
                continue;

            if (item.itemType != ShopItemType.Weapon)
                continue;

            if (item.starLevel <= unlocked)
                availableItems.Add(item);
        }

        if (availableItems.Count == 0)
            return null;

        int roll = Random.Range(0, 100);
        int targetStar = 0;

        if (unlocked >= 3 && roll < 5)
            targetStar = 3;
        else if (unlocked >= 2 && roll < 15)
            targetStar = 2;
        else if (unlocked >= 1 && roll < 35)
            targetStar = 1;

        List<ShopItem> selectedItems =
            availableItems.FindAll(item =>
                item.starLevel == targetStar
            );

        if (selectedItems.Count == 0)
            selectedItems = availableItems;

        return selectedItems[
            Random.Range(0, selectedItems.Count)
        ];
    }

    // =====================================
    // HANG VAT PHAM
    // =====================================

    void GenerateEquipmentShop()
    {
        for (int i = 0; i < 4; i++)
        {
            currentEquipment[i] = GetRandomEquipment();

            if (equipmentSlots == null ||
                i >= equipmentSlots.Length)
                continue;

            if (equipmentSlots[i] == null)
                continue;

            SetupShopSlot(
                equipmentSlots[i],
                equipmentImages,
                i,
                currentEquipment[i],
                false
            );

            equipmentSlots[i].interactable =
                currentEquipment[i] != null;
        }
    }

    ShopItem GetRandomEquipment()
    {
        if (allItems == null)
            return null;

        List<ShopItem> availableItems = allItems.FindAll(item =>
            item != null &&
            item.itemType != ShopItemType.Weapon
        );

        if (availableItems.Count == 0)
            return null;

        return availableItems[
            Random.Range(0, availableItems.Count)
        ];
    }

    // =====================================
    // HIEN THI SHOP
    // =====================================

    void SetupShopSlot(
        Button slot,
        Image[] images,
        int index,
        ShopItem item,
        bool isWeapon
    )
    {
        if (slot == null)
            return;

        Image slotImage = null;

        if (images != null && index < images.Length)
            slotImage = images[index];

        if (slotImage != null)
        {
            slotImage.sprite = item != null ? item.icon : null;
            slotImage.enabled =
                item != null && item.icon != null;
        }

        TMP_Text itemText =
            slot.GetComponentInChildren<TMP_Text>();

        if (itemText == null)
            return;

        if (item == null)
        {
            itemText.text = "Trong";
            return;
        }

        if (isWeapon)
        {
            itemText.text =
                item.itemName +
                "\n" + item.starLevel + " sao" +
                "\n" + GetBuffText(item.itemId, item.starLevel) +
                "\n" + item.price + " xu";
        }
        else
        {
            itemText.text =
                item.itemName +
                "\n" + item.description +
                "\n" + item.price + " xu";
        }
    }

    string GetBuffText(string itemId, int starLevel)
    {
        if (starLevel <= 0)
            return "Chua co buff";

        int percent = starLevel * 20;

        if (itemId == "sword")
            return "+" + percent + "% Toc danh";

        return "+" + percent + "% Toc ban";
    }

    // =====================================
    // MUA VAT PHAM VAO KHO CHUNG
    // =====================================

    void BuyEquipment(int index)
    {
        if (index < 0 || index >= 4)
            return;

        ShopItem item = currentEquipment[index];

        if (item == null)
            return;

        if (item.itemType == ShopItemType.Weapon)
        {
            ShowMessage("Day la vu khi!");
            return;
        }

        if (inventory == null || goldManager == null)
        {
            ShowMessage("Chua gan kho chung!");
            return;
        }

        if (goldManager.currentGold < item.price)
        {
            ShowMessage("Khong du xu!");
            return;
        }

        if (!goldManager.SpendGold(item.price))
        {
            ShowMessage("Khong du xu!");
            return;
        }

        if (!inventory.AddItem(item.itemId, 1))
        {
            goldManager.AddGold(item.price);
            ShowMessage("Kho vat pham da day!");
            return;
        }

        equipmentSlots[index].interactable = false;

        ShowMessage("Da mua " + item.itemName + "!");

        UpdateUI();
    }

    // =====================================
    // MUA VU KHI
    // =====================================

    void BuyItem(int index)
    {
        if (index < 0 || index >= 4)
            return;

        ShopItem item = currentItems[index];

        if (item == null)
            return;

        if (item.itemType != ShopItemType.Weapon)
        {
            ShowMessage("Vat pham nay khong phai vu khi!");
            return;
        }

        if (inventory == null || goldManager == null ||
            weaponOrbitManager == null)
        {
            ShowMessage("Chua gan du cac doi tuong!");
            return;
        }

        if (goldManager.currentGold < item.price)
        {
            ShowMessage("Khong du xu!");
            return;
        }

        if (GetWeaponPrefab(item.itemId) == null)
        {
            ShowMessage("Chua gan Prefab vu khi!");
            return;
        }

        int sameCount = inventory.CountSameWeapon(
            item.itemId, item.starLevel
        );

        // Neu da co vu khi 3 sao cung loai thi khong mo bang lua chon
        if (item.starLevel >= 3 && sameCount > 0)
        {
            ShowMessage("Vu khi da dat 3 sao!");
            return;
        }

        if (sameCount > 0)
        {
            pendingItemIndex = index;

            if (itemChoicePanel != null)
                itemChoicePanel.SetActive(true);

            if (itemChoiceTitle != null)
            {
                itemChoiceTitle.text =
                    item.itemName + " - " +
                    item.starLevel + " sao" +
                    "\n" + GetBuffText(item.itemId, item.starLevel);
            }

            if (equipButton != null)
                equipButton.interactable =
                    inventory.CountWeapons() < inventory.MaxWeapons;

            if (upgradeButton != null)
                upgradeButton.interactable =
                    item.starLevel < 3;

            ShowMessage("Hay chon cach su dung vu khi!");
            return;
        }

        BuyNewWeapon(item, index);
    }

    void BuyNewWeapon(ShopItem item, int slotIndex)
    {
        if (inventory.CountWeapons() >= inventory.MaxWeapons)
        {
            ShowMessage("Da dat gioi han kho vu khi!");
            return;
        }

        if (!goldManager.SpendGold(item.price))
        {
            ShowMessage("Khong du xu!");
            return;
        }

        if (!inventory.AddWeapon(item.itemId, item.starLevel))
        {
            goldManager.AddGold(item.price);
            ShowMessage("Khong the them vao kho!");
            return;
        }

        OwnedWeapon owned =
            inventory.weapons[inventory.weapons.Count - 1];

        GameObject prefab = GetWeaponPrefab(item.itemId);

        GameObject newObject = Instantiate(
            prefab,
            weaponOrbitManager.transform,
            false
        );

        newObject.transform.localPosition = Vector3.zero;

        WeaponStar star = newObject.GetComponent<WeaponStar>();

        if (star != null)
            star.SetStarLevel(item.starLevel);

        Sprite weaponSprite = GetWeaponSprite(
            item.itemId,
            item.starLevel
        );

        SpriteRenderer spriteRenderer =
            newObject.GetComponent<SpriteRenderer>();

        if (spriteRenderer != null && weaponSprite != null)
            spriteRenderer.sprite = weaponSprite;

        weaponOrbitManager.RegisterWeapon(
            owned, newObject.transform
        );

        if (itemSlots != null &&
            slotIndex >= 0 &&
            slotIndex < itemSlots.Length)
        {
            itemSlots[slotIndex].interactable = false;
        }

        ShowMessage("Da mua " + item.itemName + "!");

        UpdateUI();
    }

    // =====================================
    // TRANG BI
    // =====================================

    void EquipPendingItem()
    {
        if (pendingItemIndex < 0)
            return;

        ShopItem item = currentItems[pendingItemIndex];

        if (item == null)
            return;

        int oldCount = inventory.CountWeapons();

        BuyNewWeapon(item, pendingItemIndex);

        if (inventory.CountWeapons() > oldCount)
            CloseChoice();
    }

    // =====================================
    // NANG CAP
    // =====================================

    void UpgradePendingItem()
    {
        if (pendingItemIndex < 0)
            return;

        int slotIndex = pendingItemIndex;
        ShopItem item = currentItems[slotIndex];

        if (item == null)
            return;

        if (item.starLevel >= 3)
        {
            ShowMessage("Vu khi da dat 3 sao!");
            return;
        }

        if (inventory.CountWeapons() >= inventory.MaxWeapons)
        {
            ShowMessage("Kho vu khi da day!");
            return;
        }

        GameObject prefab = GetWeaponPrefab(item.itemId);

        if (prefab == null)
        {
            ShowMessage("Khong tim thay Prefab!");
            return;
        }

        if (inventory.CountSameWeapon(
            item.itemId, item.starLevel) < 1)
        {
            ShowMessage("Khong co vu khi de ghep!");
            return;
        }

        if (!goldManager.SpendGold(item.price))
        {
            ShowMessage("Khong du xu!");
            return;
        }

        if (!inventory.AddWeapon(item.itemId, item.starLevel))
        {
            goldManager.AddGold(item.price);
            ShowMessage("Khong the them vu khi!");
            return;
        }

        List<OwnedWeapon> sameWeapons =
            inventory.weapons.FindAll(w =>
                w.itemId == item.itemId &&
                w.starLevel == item.starLevel
            );

        OwnedWeapon oldWeapon1 = sameWeapons[0];
        OwnedWeapon oldWeapon2 = sameWeapons[1];

        weaponOrbitManager.RemoveOwnedWeapon(oldWeapon1);
        weaponOrbitManager.RemoveOwnedWeapon(oldWeapon2);

        if (!inventory.UpgradeWeapon(
            item.itemId, item.starLevel))
        {
            goldManager.AddGold(item.price);
            weaponOrbitManager.SyncWeaponsFromInventory();
            ShowMessage("Nang cap that bai!");
            return;
        }

        OwnedWeapon upgradedWeapon =
            inventory.weapons[inventory.weapons.Count - 1];

        int newStarLevel = item.starLevel + 1;

        GameObject upgradedObject = Instantiate(
            prefab,
            weaponOrbitManager.transform,
            false
        );

        upgradedObject.transform.localPosition = Vector3.zero;

        WeaponStar star =
            upgradedObject.GetComponent<WeaponStar>();

        if (star != null)
            star.SetStarLevel(newStarLevel);

        Sprite upgradedSprite = GetWeaponSprite(
            item.itemId,
            newStarLevel
        );

        SpriteRenderer spriteRenderer =
            upgradedObject.GetComponent<SpriteRenderer>();

        if (spriteRenderer != null && upgradedSprite != null)
            spriteRenderer.sprite = upgradedSprite;

        weaponOrbitManager.RegisterWeapon(
            upgradedWeapon,
            upgradedObject.transform
        );

        if (itemSlots != null && slotIndex < itemSlots.Length)
            itemSlots[slotIndex].interactable = false;

        ShowMessage(
            "Da nang cap " + item.itemName +
            " len " + newStarLevel + " sao!"
        );

        CloseChoice();
        UpdateUI();
    }

    // =====================================
    // HAM HO TRO
    // =====================================

    Sprite GetWeaponSprite(string itemId, int starLevel)
    {
        foreach (ShopItem item in allItems)
        {
            if (item != null &&
                item.itemId == itemId &&
                item.starLevel == starLevel &&
                item.itemType == ShopItemType.Weapon)
            {
                return item.icon;
            }
        }

        return null;
    }

    GameObject GetWeaponPrefab(string itemId)
    {
        switch (itemId)
        {
            case "sword": return swordPrefab;
            case "staff": return staffPrefab;
            case "gun": return gunPrefab;
        }

        return null;
    }

    public void Reroll()
    {
        if (remainingRerolls <= 0)
        {
            ShowMessage("Da het luot doi!");
            return;
        }

        remainingRerolls--;

        GenerateShop();
        UpdateUI();

        ShowMessage("Da doi vu khi va vat pham!");
    }

    void CancelChoice()
    {
        CloseChoice();
        ShowMessage("Da huy lua chon.");
    }

    void CloseChoice()
    {
        if (itemChoicePanel != null)
            itemChoicePanel.SetActive(false);

        pendingItemIndex = -1;
    }

    void UpdateUI()
    {
        if (goldManager != null && goldText != null)
            goldText.text = "Vang: " + goldManager.currentGold;

        if (rerollText != null)
        {
            rerollText.text =
                "Con " + remainingRerolls + " luot doi";
        }

        if (rerollButton != null)
            rerollButton.interactable = remainingRerolls > 0;
    }

    void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }
}
