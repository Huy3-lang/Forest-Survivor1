
using UnityEngine;
using System;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

    public static event Action OnLanguageChanged;

    public int CurrentLanguage { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CurrentLanguage = PlayerPrefs.GetInt("Language", 0);
    }

    public void SetVietnamese()
    {
        SetLanguage(0);
    }

    public void SetEnglish()
    {
        SetLanguage(1);
    }

    void SetLanguage(int language)
    {
        CurrentLanguage = language;

        PlayerPrefs.SetInt("Language", language);
        PlayerPrefs.Save();

        OnLanguageChanged?.Invoke();

        Debug.Log(language == 0
            ? "Da chuyen sang tieng Viet"
            : "Switched to English");
    }
}
