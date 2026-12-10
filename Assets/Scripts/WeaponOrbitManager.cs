
using UnityEngine;
using System.Collections.Generic;

public class WeaponOrbitManager : MonoBehaviour
{
    [Header("Vu khi khoi dau")]
    public Transform[] startingWeapons;

    [Header("Quan ly kho")]
    public WeaponInventory inventory;

    [Header("Cai dat xoay")]
    public float radius = 1.2f;
    public float rotationSpeed = 240f;
    public int maxActiveWeapons = 7;

    private List<Transform> activeWeapons = new List<Transform>();

    // Lien ket tung mon trong kho voi hinh anh rieng
    private class WeaponVisualEntry
    {
        public OwnedWeapon ownedWeapon;
        public Transform visual;
    }

    private List<WeaponVisualEntry> weaponVisuals =
        new List<WeaponVisualEntry>();

    private float currentAngle = 0f;

    void Start()
    {
        if (inventory == null)
            inventory = FindObjectOfType<WeaponInventory>();

        if (startingWeapons != null)
        {
            foreach (Transform weapon in startingWeapons)
            {
                if (weapon != null)
                    weapon.gameObject.SetActive(false);
            }
        }

        InitializeStartingWeapon();
        SyncWeaponsFromInventory();
    }

    void Update()
    {
        if (activeWeapons.Count == 0)
            return;

        currentAngle += rotationSpeed * Time.deltaTime;
        UpdateWeaponPositions();
    }

    // Khoi tao vu khi nguoi choi da chon
    void InitializeStartingWeapon()
    {
        if (inventory == null || startingWeapons == null ||
            startingWeapons.Length == 0)
            return;

        int selected = WeaponSelectManager.SelectedWeapon;

        if (selected < 0 || selected >= startingWeapons.Length)
            selected = 0;

        string[] ids = { "sword", "staff", "gun" };

        if (selected >= ids.Length)
            return;

        string selectedId = ids[selected];

        OwnedWeapon owned = inventory.weapons.Find(
            w => w.itemId == selectedId && w.starLevel == 0
        );

        if (owned == null)
        {
            if (!inventory.AddWeapon(selectedId, 0))
                return;

            owned = inventory.weapons[inventory.weapons.Count - 1];
        }

        owned.equipped = true;

        Transform visual = startingWeapons[selected];

        if (visual != null)
            RegisterWeapon(owned, visual);
    }

    // Dang ky hinh anh cho mot mon trong kho
    public bool RegisterWeapon(OwnedWeapon owned, Transform visual)
    {
        if (owned == null || visual == null)
            return false;

        WeaponVisualEntry existing = weaponVisuals.Find(
            e => e.ownedWeapon == owned
        );

        if (existing != null)
        {
            existing.visual = visual;
        }
        else
        {
            weaponVisuals.Add(new WeaponVisualEntry
            {
                ownedWeapon = owned,
                visual = visual
            });
        }

        if (owned.equipped && activeWeapons.Count >= maxActiveWeapons)
        {
            owned.equipped = false;
        }

        visual.gameObject.SetActive(owned.equipped);

        if (owned.equipped && !activeWeapons.Contains(visual))
            activeWeapons.Add(visual);

        if (!owned.equipped)
            activeWeapons.Remove(visual);

        UpdateWeaponStar(owned, visual);
        UpdateWeaponPositions();

        return true;
    }

    // Dong bo trang thai kho va vu khi dang hien thi
    public void SyncWeaponsFromInventory()
    {
        if (inventory == null)
            return;

        // Xoa lien ket voi mon da khong con trong kho
        for (int i = weaponVisuals.Count - 1; i >= 0; i--)
        {
            WeaponVisualEntry entry = weaponVisuals[i];

            if (!inventory.weapons.Contains(entry.ownedWeapon))
            {
                if (entry.visual != null)
                    Destroy(entry.visual.gameObject);

                activeWeapons.Remove(entry.visual);
                weaponVisuals.RemoveAt(i);
            }
        }

        activeWeapons.Clear();

        foreach (WeaponVisualEntry entry in weaponVisuals)
        {
            if (entry.visual == null || entry.ownedWeapon == null)
                continue;

            bool equipped = entry.ownedWeapon.equipped;

            if (equipped && activeWeapons.Count >= maxActiveWeapons)
            {
                entry.ownedWeapon.equipped = false;
                equipped = false;
            }

            entry.visual.gameObject.SetActive(equipped);

            if (equipped)
            {
                activeWeapons.Add(entry.visual);
                UpdateWeaponStar(entry.ownedWeapon, entry.visual);
            }
        }

        UpdateWeaponPositions();
    }

    // Trang bi hoac thao mot mon trong kho
    public bool SetWeaponEquipped(OwnedWeapon owned, bool equipped)
    {
        if (inventory == null || owned == null)
            return false;

        int index = inventory.weapons.IndexOf(owned);

        if (index < 0)
            return false;

        if (equipped)
        {
            if (activeWeapons.Count >= maxActiveWeapons)
                return false;

            if (!inventory.EquipWeapon(index))
                return false;
        }
        else
        {
            if (!inventory.UnequipWeapon(index))
                return false;
        }

        SyncWeaponsFromInventory();
        return true;
    }

    // Xoa mot mon khoi he thong hien thi
    public void RemoveOwnedWeapon(OwnedWeapon owned)
    {
        if (owned == null)
            return;

        WeaponVisualEntry entry = weaponVisuals.Find(
            e => e.ownedWeapon == owned
        );

        if (entry == null)
            return;

        if (entry.visual != null)
        {
            activeWeapons.Remove(entry.visual);
            Destroy(entry.visual.gameObject);
        }

        weaponVisuals.Remove(entry);
        UpdateWeaponPositions();
    }

    void UpdateWeaponStar(OwnedWeapon owned, Transform visual)
    {
        if (owned == null || visual == null)
            return;

        WeaponStar star = visual.GetComponent<WeaponStar>();

        if (star != null)
            star.SetStarLevel(owned.starLevel);
    }

    // Cac ham tuong thich voi code cu
    public void AddWeapon(Transform newWeapon)
    {
        if (newWeapon == null)
            return;

        if (activeWeapons.Count >= maxActiveWeapons)
            return;

        if (activeWeapons.Contains(newWeapon))
            return;

        newWeapon.gameObject.SetActive(true);
        activeWeapons.Add(newWeapon);

        UpdateWeaponPositions();
    }

    public bool CanAddWeapon(Transform weapon)
    {
        return weapon != null &&
               activeWeapons.Count < maxActiveWeapons &&
               !activeWeapons.Contains(weapon);
    }

    public bool HasWeapon(Transform weapon)
    {
        return weapon != null && activeWeapons.Contains(weapon);
    }

    public void RemoveWeapon(Transform weapon)
    {
        if (weapon == null)
            return;

        if (activeWeapons.Contains(weapon))
        {
            activeWeapons.Remove(weapon);
            weapon.gameObject.SetActive(false);

            UpdateWeaponPositions();
        }
    }

    public int GetActiveWeaponCount()
    {
        return activeWeapons.Count;
    }

    public List<Transform> GetActiveWeapons()
    {
        return activeWeapons;
    }

    void UpdateWeaponPositions()
    {
        if (activeWeapons.Count == 0)
            return;

        float angleStep = 360f / activeWeapons.Count;

        for (int i = 0; i < activeWeapons.Count; i++)
        {
            Transform weapon = activeWeapons[i];

            if (weapon == null)
                continue;

            float angle = currentAngle + angleStep * i;
            float radian = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(radian) * radius;
            float y = Mathf.Sin(radian) * radius;

            weapon.localPosition = new Vector3(x, y, 0);
        }
    }
}
