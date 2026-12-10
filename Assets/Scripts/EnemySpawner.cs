
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Quai thuong")]
    public GameObject enemyPrefab;
    public Transform player;

    [Header("Cai dat Spawn")]
    public float spawnInterval = 6f;
    public float spawnRadius = 8f;
    public int maxEnemies = 40;

    [Header("So quai moi dot")]
    public int baseMinGroupSize = 3;
    public int baseMaxGroupSize = 5;
    public int extraEnemiesPerStage = 1;

    [Header("Do kho theo man")]
    public float intervalDecreasePerStage = 0.2f;
    public float minSpawnInterval = 1f;
    public int extraMaxEnemiesPerStage = 10;

    [Header("Quai ban dan don - Tu man 4")]
    public GameObject shooterEnemyPrefab;
    public float shooterSpawnInterval = 8f;
    public int shooterMinAmount = 1;
    public int shooterMaxAmount = 5;

    [Header("Quai ban dan vong - Tu man 8")]
    public GameObject circleShooterPrefab;
    public float circleSpawnInterval = 10f;
    public int circleMinAmount = 1;
    public int circleBaseMaxAmount = 3;

    [Header("Quai xuat hien dau man")]
    public int initialEnemyAmount = 5;

    private float spawnTimer;
    private float shooterTimer;
    private float circleShooterTimer;

    private int currentStage = 1;

    private bool spawningEnabled = true;

    void Update()
    {
        if (!spawningEnabled)
            return;

        if (enemyPrefab == null || player == null)
            return;

        // Spawn quai thuong
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnEnemyGroup();
        }

        // Spawn quai ban dan don tu man 4
        if (currentStage >= 4 && shooterEnemyPrefab != null)
        {
            shooterTimer += Time.deltaTime;

            if (shooterTimer >= shooterSpawnInterval)
            {
                shooterTimer = 0f;

                int amount = Random.Range(
                    shooterMinAmount,
                    shooterMaxAmount + 1
                );

                SpawnSpecialEnemyGroup(
                    shooterEnemyPrefab,
                    amount
                );
            }
        }

        // Spawn quai ban dan vong tu man 8
        if (currentStage >= 8 && circleShooterPrefab != null)
        {
            circleShooterTimer += Time.deltaTime;

            if (circleShooterTimer >= circleSpawnInterval)
            {
                circleShooterTimer = 0f;

                int stageBonus = (currentStage - 8) / 2;

                int maxAmount = Mathf.Min(
                    5,
                    circleBaseMaxAmount + stageBonus
                );

                int amount = Random.Range(
                    circleMinAmount,
                    maxAmount + 1
                );

                SpawnSpecialEnemyGroup(
                    circleShooterPrefab,
                    amount
                );
            }
        }
    }

    void SpawnEnemyGroup()
    {
        int currentEnemyCount =
            GameObject.FindGameObjectsWithTag("Enemy").Length;

        int availableSlots = maxEnemies - currentEnemyCount;

        if (availableSlots <= 0)
            return;

        int stageBonus =
            (currentStage - 1) * extraEnemiesPerStage;

        int minAmount = baseMinGroupSize + stageBonus;
        int maxAmount = baseMaxGroupSize + stageBonus;

        int amount = Random.Range(
            minAmount,
            maxAmount + 1
        );

        amount = Mathf.Min(amount, availableSlots);

        for (int i = 0; i < amount; i++)
        {
            SpawnOneEnemy(enemyPrefab);
        }

        Debug.Log(
            "Man " + currentStage +
            " | Spawn " + amount + " quai thuong"
        );
    }

    void SpawnSpecialEnemyGroup(GameObject prefab, int amount)
    {
        int currentEnemyCount =
            GameObject.FindGameObjectsWithTag("Enemy").Length;

        int availableSlots = maxEnemies - currentEnemyCount;

        if (availableSlots <= 0)
            return;

        amount = Mathf.Min(amount, availableSlots);

        for (int i = 0; i < amount; i++)
        {
            SpawnOneEnemy(prefab);
        }

        Debug.Log(
            "Man " + currentStage +
            " | Spawn " + amount +
            " quai dac biet: " + prefab.name
        );
    }

    void SpawnOneEnemy(GameObject prefab)
    {
        if (prefab == null || player == null)
            return;

        Vector2 randomDirection =
            Random.insideUnitCircle.normalized;

        Vector2 spawnPosition =
            (Vector2)player.position +
            randomDirection * Random.Range(6f, spawnRadius);

        Instantiate(
            prefab,
            spawnPosition,
            Quaternion.identity
        );
    }

    // Spawn 5 quai thuong ngay khi bat dau man
    void SpawnInitialEnemies()
    {
        if (enemyPrefab == null || player == null)
            return;

        int amount = Mathf.Min(
            initialEnemyAmount,
            maxEnemies
        );

        for (int i = 0; i < amount; i++)
        {
            SpawnOneEnemy(enemyPrefab);
        }

        Debug.Log(
            "Man " + currentStage +
            " | Spawn dau man: " + amount + " quai thuong"
        );
    }

    // Dung spawn va xoa tat ca quai khi het man
    public void StopSpawningAndClearEnemies()
    {
        spawningEnabled = false;

        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }

        Debug.Log("Da dung spawn va xoa tat ca quai!");
    }

    public void SetStage(int stage)
    {
        currentStage = Mathf.Max(1, stage);

        spawnInterval = Mathf.Max(
            minSpawnInterval,
            6f - (currentStage - 1) * intervalDecreasePerStage
        );

        maxEnemies = 40 +
            (currentStage - 1) * extraMaxEnemiesPerStage;

        spawnTimer = 0f;
        shooterTimer = 0f;
        circleShooterTimer = 0f;

        spawningEnabled = true;

        SpawnInitialEnemies();

        Debug.Log(
            "Man " + currentStage +
            " | Toc do spawn: " + spawnInterval +
            " | Toi da quai: " + maxEnemies
        );
    }
}
