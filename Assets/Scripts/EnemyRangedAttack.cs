
using UnityEngine;

public class EnemyRangedAttack : MonoBehaviour
{
    public enum AttackType
    {
        Single,
        Circle
    }

    [Header("Loai tan cong")]
    public AttackType attackType;

    [Header("Dan")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Toc do ban")]
    public float attackInterval = 1.8f;

    [Header("Tam ban")]
    public float attackRange = 10f;

    [Header("Do lech dan don")]
    public float randomSpread = 12f;

    [Header("Ban dan vong")]
    public int circleBulletCount = 12;

    private Transform player;
    private float attackTimer;

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        attackTimer = Random.Range(0f, attackInterval);
    }

    void Update()
    {
        if (player == null || bulletPrefab == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > attackRange)
            return;

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            attackTimer = 0f;

            if (attackType == AttackType.Single)
            {
                ShootSingle();
            }
            else
            {
                ShootCircle();
            }
        }
    }

    void ShootSingle()
    {
        Vector2 direction =
            (player.position - transform.position).normalized;

        float randomAngle =
            Random.Range(-randomSpread, randomSpread);

        direction = RotateDirection(direction, randomAngle);

        CreateBullet(direction);
    }

    void ShootCircle()
    {
        int amount = Mathf.Max(1, circleBulletCount);

        float angleStep = 360f / amount;

        for (int i = 0; i < amount; i++)
        {
            float angle = i * angleStep;

            Vector2 direction = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad)
            );

            CreateBullet(direction);
        }
    }

    Vector2 RotateDirection(Vector2 direction, float angle)
    {
        float radians = angle * Mathf.Deg2Rad;

        float x =
            direction.x * Mathf.Cos(radians) -
            direction.y * Mathf.Sin(radians);

        float y =
            direction.x * Mathf.Sin(radians) +
            direction.y * Mathf.Cos(radians);

        return new Vector2(x, y).normalized;
    }

    void CreateBullet(Vector2 direction)
    {
        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : transform.position;

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.identity
        );

        EnemyProjectile projectile =
            bullet.GetComponent<EnemyProjectile>();

        if (projectile != null)
        {
            projectile.SetDirection(direction);
        }
    }
}
