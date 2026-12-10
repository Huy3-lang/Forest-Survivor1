
using UnityEngine;

public class Trap : MonoBehaviour
{
    [Header("Cai dat bay")]
    public int maxKills = 4;

    private int currentKills = 0;

    private bool isActive = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive)
            return;

        if (!other.CompareTag("Enemy"))
            return;

        EnemyHealth enemy = other.GetComponent<EnemyHealth>();

        if (enemy == null)
            enemy = other.GetComponentInParent<EnemyHealth>();

        if (enemy == null)
            return;

        currentKills++;

        enemy.TakeDamage(enemy.maxHealth);

        Debug.Log("Bay da tieu diet " + currentKills + "/4 quai");

        if (currentKills >= maxKills)
        {
            isActive = false;
            Destroy(gameObject);
        }
    }
}
