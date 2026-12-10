
using UnityEngine;

public class GoldPickup : MonoBehaviour
{
    public int goldAmount = 1;
    public float flySpeed = 12f;

    private Transform target;
    private bool isFlying = false;
    private bool collected = false;

    void Update()
    {
        if (!isFlying || target == null || collected)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            flySpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            CollectGold();
        }
    }

    public void FlyToPlayer(Transform player)
    {
        if (collected || isFlying || player == null)
            return;

        target = player;
        isFlying = true;

        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
            col.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CollectGold();
        }
    }

    void CollectGold()
    {
        if (collected)
            return;

        collected = true;

        GoldManager manager = FindObjectOfType<GoldManager>();

        if (manager != null)
            manager.AddGold(goldAmount);

        Destroy(gameObject);
    }
}
