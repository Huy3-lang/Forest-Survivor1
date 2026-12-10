
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class CustomMusicDropdown : MonoBehaviour
{
    [Header("Quan ly nhac")]
    public BackgroundMusicManager musicManager;

    [Header("Nut chon nhac")]
    public Button dropdownButton;
    public TMP_Text selectedMusicText;

    [Header("Giao dien danh sach")]
    public float listHeight = 350f;
    public float itemHeight = 45f;
    public float listWidth = 400f;

    private GameObject listPanel;
    private RectTransform content;
    private bool isOpen = false;

    private readonly List<Button> musicButtons = new List<Button>();

    void Start()
    {
        if (musicManager == null)
            musicManager = FindObjectOfType<BackgroundMusicManager>();

        if (dropdownButton == null)
            dropdownButton = GetComponent<Button>();

        if (musicManager == null || dropdownButton == null)
        {
            Debug.LogError("Chua gan MusicManager hoac Button!");
            return;
        }

        dropdownButton.onClick.AddListener(ToggleList);

        CreateMusicList();

        if (selectedMusicText != null &&
            musicManager.musicTracks.Length > 0)
        {
            int index = Mathf.Clamp(
                PlayerPrefs.GetInt("SelectedMusicTrack", 0),
                0,
                musicManager.musicTracks.Length - 1
            );

            selectedMusicText.text =
                musicManager.musicTracks[index].name;
        }
    }

    void CreateMusicList()
    {
        Canvas canvas = GetComponentInParent<Canvas>();

        if (canvas == null)
        {
            Debug.LogError("Khong tim thay Canvas!");
            return;
        }

        listPanel = new GameObject(
            "CustomMusicList",
            typeof(RectTransform),
            typeof(Image),
            typeof(ScrollRect)
        );

        listPanel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect =
            listPanel.GetComponent<RectTransform>();

        panelRect.sizeDelta = new Vector2(listWidth, listHeight);

        Vector3[] corners = new Vector3[4];
        GetComponent<RectTransform>().GetWorldCorners(corners);

        Vector3 belowButton = corners[0];

        panelRect.position = belowButton +
            new Vector3(listWidth / 2f, -listHeight / 2f, 0);

        Image panelImage = listPanel.GetComponent<Image>();
        panelImage.color = new Color(0.08f, 0.08f, 0.08f, 0.97f);

        ScrollRect scroll = listPanel.GetComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;

        GameObject viewport = new GameObject(
            "Viewport",
            typeof(RectTransform),
            typeof(Image),
            typeof(RectMask2D)
        );

        viewport.transform.SetParent(listPanel.transform, false);

        RectTransform viewportRect =
            viewport.GetComponent<RectTransform>();

        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = Vector2.zero;
        viewportRect.offsetMax = Vector2.zero;

        viewport.GetComponent<Image>().color = Color.white;

        scroll.viewport = viewportRect;

        GameObject contentObject = new GameObject(
            "Content",
            typeof(RectTransform),
            typeof(VerticalLayoutGroup),
            typeof(ContentSizeFitter)
        );

        contentObject.transform.SetParent(viewport.transform, false);

        content = contentObject.GetComponent<RectTransform>();

        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;

        VerticalLayoutGroup layout =
            contentObject.GetComponent<VerticalLayoutGroup>();

        layout.spacing = 2;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter =
            contentObject.GetComponent<ContentSizeFitter>();

        fitter.horizontalFit =
            ContentSizeFitter.FitMode.Unconstrained;

        fitter.verticalFit =
            ContentSizeFitter.FitMode.PreferredSize;

        scroll.content = content;

        BuildButtons();

        listPanel.SetActive(false);
    }

    void BuildButtons()
    {
        foreach (AudioClip clip in musicManager.musicTracks)
        {
            if (clip == null)
                continue;

            GameObject item = new GameObject(
                clip.name,
                typeof(RectTransform),
                typeof(Image),
                typeof(Button)
            );

            item.transform.SetParent(content, false);

            LayoutElement layout =
                item.AddComponent<LayoutElement>();

            layout.preferredHeight = itemHeight;
            layout.minHeight = itemHeight;

            Image background = item.GetComponent<Image>();
            background.color = new Color(0.16f, 0.16f, 0.16f);

            Button button = item.GetComponent<Button>();

            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.16f, 0.16f, 0.16f);
            colors.highlightedColor = new Color(0.35f, 0.35f, 0.35f);
            colors.pressedColor = new Color(0.5f, 0.5f, 0.5f);
            colors.selectedColor = new Color(0.3f, 0.3f, 0.3f);
            colors.fadeDuration = 0.1f;
            button.colors = colors;

            GameObject textObject = new GameObject(
                "MusicName",
                typeof(RectTransform),
                typeof(TextMeshProUGUI)
            );

            textObject.transform.SetParent(item.transform, false);

            RectTransform textRect =
                textObject.GetComponent<RectTransform>();

            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(15, 0);
            textRect.offsetMax = new Vector2(-10, 0);

            TMP_Text text = textObject.GetComponent<TMP_Text>();
            text.text = clip.name;
            text.fontSize = 20;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.raycastTarget = false;

            button.onClick.AddListener(() => SelectMusic(clip));

            musicButtons.Add(button);
        }
    }

    void ToggleList()
    {
        isOpen = !isOpen;

        if (listPanel != null)
            listPanel.SetActive(isOpen);
    }

    void SelectMusic(AudioClip clip)
    {
        int index = System.Array.IndexOf(
            musicManager.musicTracks,
            clip
        );

        if (index < 0)
            return;

        musicManager.PlayTrack(index);

        if (selectedMusicText != null)
            selectedMusicText.text = clip.name;

        isOpen = false;
        listPanel.SetActive(false);
    }

    void OnDestroy()
    {
        if (dropdownButton != null)
            dropdownButton.onClick.RemoveListener(ToggleList);
    }
}
