
using UnityEngine;
using TMPro;

public class LocalizedText : MonoBehaviour
{
    public string vietnamese;
    public string english;

    private TMP_Text textComponent;

    void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        LanguageManager.OnLanguageChanged += UpdateLanguage;
        UpdateLanguage();
    }

    void OnDisable()
    {
        LanguageManager.OnLanguageChanged -= UpdateLanguage;
    }

    void Start()
    {
        UpdateLanguage();
    }

    public void UpdateLanguage()
    {
        if (textComponent == null)
            textComponent = GetComponent<TMP_Text>();

        if (textComponent == null)
            return;

        int language = LanguageManager.Instance != null
            ? LanguageManager.Instance.CurrentLanguage
            : PlayerPrefs.GetInt("Language", 0);

        textComponent.text = language == 0
            ? vietnamese
            : english;
    }
}
