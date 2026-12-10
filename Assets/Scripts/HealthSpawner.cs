
using UnityEngine;

public class HealthSpawner : MonoBehaviour
{
    [Header("Vat pham hoi mau")]
    public GameObject healthPrefab;

    [Header("Nguoi choi")]
    public Transform player;

    [Header("Thoi gian")]
    public float spawnInterval = 60f;

    [Header("Vi tri xuat hien")]
    public float spawnRadius = 6f;

    private float spawnTimer;

    void Update()
    {
        if (healthPrefab == null || player == null)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnHealth();
        }
    }

    void SpawnHealth()
    {
        Vector2 randomDirection =
            Random.insideUnitCircle.normalized;

        Vector2 spawnPosition =
            (Vector2)player.position +
            randomDirection * Random.Range(3f, spawnRadius);

        Instantiate(
            healthPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Debug.Log("Da xuat hien vat pham hoi mau!");
    }
}
