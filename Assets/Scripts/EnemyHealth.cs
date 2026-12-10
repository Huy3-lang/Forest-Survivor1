
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Mau quai")]
    public int maxHealth = 1;

    [Header("Roi vang")]
    public GameObject goldPrefab;
    public int minGold = 1;
    public int maxGold = 3;

    [Header("Roi mau")]
    public GameObject healthPrefab;

    [Range(0f, 1f)]
    public float healthDropChance = 0.08f;

    private int currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        // ROI VANG
        if (goldPrefab != null)
        {
            GameObject gold = Instantiate(
                goldPrefab,
                transform.position,
                Quaternion.identity
            );

            GoldPickup pickup = gold.GetComponent<GoldPickup>();

            if (pickup != null)
            {
                pickup.goldAmount =
                    Random.Range(minGold, maxGold + 1);
            }
        }

        // CO TY LE ROI MAU
        if (healthPrefab != null &&
            Random.value < healthDropChance)
        {
            Instantiate(
                healthPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}
