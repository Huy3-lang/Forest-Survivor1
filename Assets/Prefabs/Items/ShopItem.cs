
using UnityEngine;

public enum ShopItemType
{
    Weapon,
    Equipment,
    Consumable
}

[System.Serializable]
public class ShopItem
{
    [Header("Thong tin vat pham")]
    public string itemId;
    public string itemName;

    public ShopItemType itemType;

    [Range(0, 3)]
    public int starLevel = 0;

    public int price = 4;

    [TextArea]
    public string description;

    public Sprite icon;

    [Header("Hieu ung vat pham")]
    public float duration = 10f;

    public float moveSpeedBuff = 0f;
    public float attackSpeedBuff = 0f;
    public float armorBuff = 0f;
    public float damageBuff = 0f;

    [Header("Hieu ung bat loi")]
    public float moveSpeedDebuff = 0f;
    public float attackSpeedDebuff = 0f;
    public float armorDebuff = 0f;
    public float damageDebuff = 0f;
}
