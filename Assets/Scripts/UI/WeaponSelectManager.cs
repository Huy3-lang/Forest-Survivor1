
using UnityEngine;
using UnityEngine.UI;

public class WeaponSelectManager : MonoBehaviour
{
    [Header("Nut chon vu khi")]
    public Image[] weaponButtons;

    [Header("Anh vu khi hien thi")]
    public Image selectedWeaponImage;

    [Header("Danh sach anh vu khi")]
    public Sprite[] weaponSprites;

    private Color normalColor = new Color32(48, 70, 56, 255);
    private Color selectedColor = new Color32(223, 217, 35, 255);

    public static int SelectedWeapon { get; private set; } = 0;

    void Start()
    {
        SelectWeapon(SelectedWeapon);
    }

    public void SelectWeapon(int index)
    {
        if (weaponButtons == null ||
            index < 0 || index >= weaponButtons.Length)
            return;

        SelectedWeapon = index;

        for (int i = 0; i < weaponButtons.Length; i++)
        {
            if (weaponButtons[i] != null)
            {
                weaponButtons[i].color =
                    (i == SelectedWeapon) ? selectedColor : normalColor;
            }
        }

        UpdateWeaponImage();

        Debug.Log("Da chon vu khi: " + SelectedWeapon);
    }

    void UpdateWeaponImage()
    {
        if (selectedWeaponImage == null ||
            weaponSprites == null ||
            SelectedWeapon >= weaponSprites.Length)
            return;

        selectedWeaponImage.sprite = weaponSprites[SelectedWeapon];

        selectedWeaponImage.enabled =
            weaponSprites[SelectedWeapon] != null;
    }
}
