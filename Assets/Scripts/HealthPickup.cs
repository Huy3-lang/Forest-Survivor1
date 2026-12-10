
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 15;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        collected = true;

        playerHealth.Heal(healAmount);

        Destroy(gameObject);
    }
}
