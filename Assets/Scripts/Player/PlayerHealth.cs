
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Mau goc")]
    public int maxHealth = 100;
    public int currentHealth;

    private int baseMaxHealth;
    private int equipmentHealthBonus = 0;

    [Header("Thanh mau")]
    public Slider healthBar;
    public TMP_Text healthText;

    [Header("Game Over")]
    public GameOverManager gameOverManager;

    [Header("Thoi gian bat tu")]
    public float invincibleDuration = 0.8f;

    private bool isDead = false;
    private bool isInvincible = false;

    void Start()
    {
        baseMaxHealth = maxHealth;
        UpdateMaxHealth();

        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void SetEquipmentHealthBonus(int bonus)
    {
        int oldMaxHealth = maxHealth;

        equipmentHealthBonus = Mathf.Max(0, bonus);

        UpdateMaxHealth();

        if (maxHealth > oldMaxHealth)
        {
            currentHealth += maxHealth - oldMaxHealth;
        }

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();
    }

    void UpdateMaxHealth()
    {
        maxHealth = baseMaxHealth + equipmentHealthBonus;
    }

    // HAM HOI MAU
    public void Heal(int amount)
    {
        if (isDead || amount <= 0)
            return;

        int oldHealth = currentHealth;

        currentHealth = Mathf.Min(
            currentHealth + amount,
            maxHealth
        );

        if (currentHealth > oldHealth)
        {
            UpdateHealthUI();

            Debug.Log("Hoi mau: +" +
                (currentHealth - oldHealth) +
                " HP | HP hien tai: " + currentHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible)
            return;

        if (damage <= 0)
            return;

        currentHealth -= damage;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();

        Debug.Log("HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            isDead = true;

            if (gameOverManager != null)
                gameOverManager.GameOver();

            return;
        }

        StartCoroutine(InvincibleCoroutine());
    }

    IEnumerator InvincibleCoroutine()
    {
        isInvincible = true;

        yield return new WaitForSeconds(invincibleDuration);

        isInvincible = false;
    }

    void UpdateHealthUI()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        if (healthText != null)
        {
            healthText.text = currentHealth + "/" + maxHealth;
        }
    }
}
