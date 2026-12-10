
using UnityEngine;

public class PlayerItemEffects : MonoBehaviour
{
    [Header("Nhan vat")]
    public PlayerMovement playerMovement;
    public PlayerHealth playerHealth;
    public WeaponAutoAttack weaponAutoAttack;

    [Header("Hieu ung dang duoc cong")]
    public float moveSpeedBonus = 0f;
    public float attackSpeedBonus = 0f;
    public int maxHealthBonus = 0;

    void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (weaponAutoAttack == null)
            weaponAutoAttack = GetComponent<WeaponAutoAttack>();
    }

    public void AddEquipmentEffect(ShopItem item)
    {
        if (item == null)
            return;

        moveSpeedBonus += item.moveSpeedBuff;
        attackSpeedBonus += item.attackSpeedBuff;
        maxHealthBonus += Mathf.RoundToInt(item.armorBuff);

        UpdateEffects();
    }

    public void RemoveEquipmentEffect(ShopItem item)
    {
        if (item == null)
            return;

        moveSpeedBonus -= item.moveSpeedBuff;
        attackSpeedBonus -= item.attackSpeedBuff;
        maxHealthBonus -= Mathf.RoundToInt(item.armorBuff);

        moveSpeedBonus = Mathf.Max(0, moveSpeedBonus);
        attackSpeedBonus = Mathf.Max(0, attackSpeedBonus);
        maxHealthBonus = Mathf.Max(0, maxHealthBonus);

        UpdateEffects();
    }

    void UpdateEffects()
    {
        if (playerMovement != null)
        {
            playerMovement.moveSpeed =
                Mathf.Max(0.1f, playerMovement.baseMoveSpeed + moveSpeedBonus);
        }

        if (playerHealth != null)
        {
            playerHealth.SetEquipmentHealthBonus(maxHealthBonus);
        }

        if (weaponAutoAttack != null)
        {
            weaponAutoAttack.SetEquipmentAttackSpeedBonus(
                attackSpeedBonus
            );
        }
    }
}
