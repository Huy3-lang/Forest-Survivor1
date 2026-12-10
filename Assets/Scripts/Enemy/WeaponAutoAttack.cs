
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WeaponAutoAttack : MonoBehaviour
{
    [Header("Quan ly vu khi")]
    public WeaponOrbitManager weaponOrbitManager;

    [Header("Dan rieng cho tung vu khi")]
    public GameObject projectilePrefab;
    public GameObject bulletPrefab;

    [Header("Tam tan cong")]
    public float attackRange = 6f;
    public float gunRange = 4f;
    public float swordRange = 2.8f;

    [Header("Toc do tan cong goc")]
    public float swordAttackInterval = 0.15f;
    public float staffAttackInterval = 1.2f;
    public float gunAttackInterval = 2.5f;

    [Header("Toc do vung kiem")]
    public float swordSlashDuration = 0.1f;
    public float swordSlashAngle = 180f;

    [Header("So quai kiem co the danh")]
    public int maxSwordTargets = 3;

    private Dictionary<Transform, float> attackTimers =
        new Dictionary<Transform, float>();

    private bool isSwordAttacking = false;
    private float equipmentAttackSpeedBonus = 0f;

    public void SetEquipmentAttackSpeedBonus(float bonus)
    {
        equipmentAttackSpeedBonus = Mathf.Max(0f, bonus);
    }

    void Update()
    {
        if (weaponOrbitManager == null)
            return;

        List<Transform> weapons =
            weaponOrbitManager.GetActiveWeapons();

        GameObject target = FindNearestEnemy();

        if (target == null)
            return;

        foreach (Transform weapon in weapons)
        {
            if (weapon == null || !weapon.gameObject.activeInHierarchy)
                continue;

            if (!attackTimers.ContainsKey(weapon))
                attackTimers[weapon] = 0f;

            attackTimers[weapon] += Time.deltaTime;

            int weaponType = GetWeaponType(weapon.name);

            if (weaponType == -1)
                continue;

            WeaponStar star = weapon.GetComponent<WeaponStar>();

            float starMultiplier = star != null
                ? star.GetAttackSpeedMultiplier()
                : 1f;

            float equipmentMultiplier =
                1f + equipmentAttackSpeedBonus / 100f;

            float multiplier =
                starMultiplier * equipmentMultiplier;

            float distance = Vector2.Distance(
                transform.position,
                target.transform.position
            );

            // KIEM
            if (weaponType == 0)
            {
                float interval =
                    swordAttackInterval / multiplier;

                if (distance <= swordRange &&
                    attackTimers[weapon] >= interval &&
                    !isSwordAttacking)
                {
                    attackTimers[weapon] = 0f;
                    StartCoroutine(SwordSlash(weapon));
                }
            }
            // TRUONG VA SUNG
            else
            {
                float baseInterval = weaponType == 1
                    ? staffAttackInterval
                    : gunAttackInterval;

                float currentRange = weaponType == 1
                    ? attackRange
                    : gunRange;

                float interval = baseInterval / multiplier;

                if (distance <= currentRange &&
                    attackTimers[weapon] >= interval)
                {
                    Shoot(weapon, target, weaponType);
                    attackTimers[weapon] = 0f;
                }
            }
        }
    }

    int GetWeaponType(string weaponName)
    {
        weaponName = weaponName.ToLower();

        if (weaponName.Contains("sword"))
            return 0;

        if (weaponName.Contains("staff"))
            return 1;

        if (weaponName.Contains("gun"))
            return 2;

        return -1;
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        GameObject nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    void Shoot(Transform weapon, GameObject target, int weaponType)
    {
        if (target == null)
            return;

        GameObject selectedPrefab = weaponType == 1
            ? projectilePrefab
            : bulletPrefab;

        if (selectedPrefab == null)
            return;

        Vector2 direction = (
            target.transform.position - weapon.position
        ).normalized;

        GameObject bullet = Instantiate(
            selectedPrefab,
            weapon.position,
            Quaternion.identity
        );

        Projectile projectile =
            bullet.GetComponent<Projectile>();

        if (projectile != null)
        {
            Color bulletColor = weaponType == 1
                ? new Color(1f, 0.3f, 0.05f)
                : Color.yellow;

            projectile.Initialize(direction, bulletColor);
        }
        else
        {
            Debug.LogError(
                "Prefab dan chua co script Projectile: " +
                selectedPrefab.name
            );
        }
    }

    IEnumerator SwordSlash(Transform weapon)
    {
        if (weapon == null)
            yield break;

        isSwordAttacking = true;

        Quaternion originalRotation = weapon.localRotation;

        float timer = 0f;

        while (timer < swordSlashDuration)
        {
            if (weapon == null)
                break;

            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(
                timer / swordSlashDuration
            );

            float angle = Mathf.Lerp(
                swordSlashAngle / 2f,
                -swordSlashAngle / 2f,
                progress
            );

            weapon.localRotation =
                originalRotation * Quaternion.Euler(0, 0, angle);

            yield return null;
        }

        if (weapon != null)
            weapon.localRotation = originalRotation;

        DamageNearestEnemies();

        isSwordAttacking = false;
    }

    void DamageNearestEnemies()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        List<GameObject> targets = new List<GameObject>();

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance <= swordRange)
            {
                targets.Add(enemy);
            }
        }

        targets.Sort((a, b) =>
        {
            float distanceA = Vector2.Distance(
                transform.position,
                a.transform.position
            );

            float distanceB = Vector2.Distance(
                transform.position,
                b.transform.position
            );

            return distanceA.CompareTo(distanceB);
        });

        int count = Mathf.Min(maxSwordTargets, targets.Count);

        for (int i = 0; i < count; i++)
        {
            if (targets[i] == null)
                continue;

            EnemyHealth enemyHealth =
                targets[i].GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(1);
            }
        }
    }
}
