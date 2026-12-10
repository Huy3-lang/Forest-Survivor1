
using UnityEngine;
using UnityEngine.UI;

public class SettingsUIController : MonoBehaviour
{
    [Header("Giao dien")]
    public GameObject settingsPanel;

    [Header("Am thanh")]
    public AudioSource backgroundMusic;
    public Slider musicSlider;

    [Header("Nut dieu khien")]
    public Button keyboardButton;
    public Button mouseButton;

    [Header("Nut ngon ngu")]
    public Button vietnameseButton;
    public Button englishButton;

    void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // Am thanh
        if (backgroundMusic != null && musicSlider != null)
        {
            musicSlider.value = backgroundMusic.volume;
            musicSlider.onValueChanged.RemoveListener(ChangeVolume);
            musicSlider.onValueChanged.AddListener(ChangeVolume);
        }

        // Dieu khien
        if (keyboardButton != null)
        {
            keyboardButton.onClick.RemoveListener(SelectKeyboard);
            keyboardButton.onClick.AddListener(SelectKeyboard);
        }

        if (mouseButton != null)
        {
            mouseButton.onClick.RemoveListener(SelectMouse);
            mouseButton.onClick.AddListener(SelectMouse);
        }

        // Ngon ngu
        if (vietnameseButton != null)
        {
            vietnameseButton.onClick.RemoveListener(ChangeToVietnamese);
            vietnameseButton.onClick.AddListener(ChangeToVietnamese);
        }

        if (englishButton != null)
        {
            englishButton.onClick.RemoveListener(ChangeToEnglish);
            englishButton.onClick.AddListener(ChangeToEnglish);
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void ChangeVolume(float volume)
    {
        if (backgroundMusic != null)
            backgroundMusic.volume = volume;
    }

    public void SelectKeyboard()
    {
        PlayerPrefs.SetInt("ControlMode", 0);
        PlayerPrefs.Save();

        Debug.Log("Da chon dieu khien bang ban phim");
    }

    public void SelectMouse()
    {
        PlayerPrefs.SetInt("ControlMode", 1);
        PlayerPrefs.Save();

        Debug.Log("Da chon dieu khien bang chuot");
    }

    public void ChangeToVietnamese()
    {
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.SetVietnamese();
        }
        else
        {
            Debug.LogError("Khong tim thay LanguageManager!");
        }
    }

    public void ChangeToEnglish()
    {
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.SetEnglish();
        }
        else
        {
            Debug.LogError("Khong tim thay LanguageManager!");
        }
    }
}
