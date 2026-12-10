
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterSelectManager : MonoBehaviour
{
    [Header("Nut chon nhan vat")]
    public Image[] characterButtons;

    [Header("Anh nhan vat hien thi")]
    public Image selectedCharacterImage;

    [Header("Danh sach anh 3 nhan vat")]
    public Sprite[] characterSprites;

    private int selectedCharacter = 0;

    private Color normalColor = new Color32(48, 70, 56, 255);
    private Color selectedColor = new Color32(223, 217, 35, 255);

    public static int SelectedCharacter { get; private set; } = 0;

    void Start()
    {
        selectedCharacter = SelectedCharacter;

        UpdateCharacterButtons();
        UpdateCharacterImage();
    }

    public void SelectCharacter(int index)
    {
        if (characterButtons == null ||
            index < 0 || index >= characterButtons.Length)
            return;

        selectedCharacter = index;
        SelectedCharacter = index;

        UpdateCharacterButtons();
        UpdateCharacterImage();

        Debug.Log("Da chon nhan vat: " + SelectedCharacter);
    }

    void UpdateCharacterButtons()
    {
        for (int i = 0; i < characterButtons.Length; i++)
        {
            if (characterButtons[i] == null)
                continue;

            characterButtons[i].color =
                (i == selectedCharacter) ? selectedColor : normalColor;
        }
    }

    void UpdateCharacterImage()
    {
        if (selectedCharacterImage == null ||
            characterSprites == null ||
            selectedCharacter >= characterSprites.Length)
            return;

        selectedCharacterImage.sprite =
            characterSprites[selectedCharacter];

        selectedCharacterImage.enabled =
            characterSprites[selectedCharacter] != null;
    }

    public void ConfirmSelection()
    {
        Debug.Log("Nhan vat: " + SelectedCharacter);
        Debug.Log("Vu khi: " + WeaponSelectManager.SelectedWeapon);

        SceneManager.LoadScene("ForestSurvival");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
