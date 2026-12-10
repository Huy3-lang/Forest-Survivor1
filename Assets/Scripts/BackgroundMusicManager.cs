
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BackgroundMusicManager : MonoBehaviour
{
    private static BackgroundMusicManager instance;

    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Danh sach bai nhac")]
    public AudioClip[] musicTracks;

    [Header("Giao dien Settings")]
    public Slider musicSlider;
    public TMP_Dropdown musicDropdown;

    private int currentTrackIndex = 0;

    private const string TRACK_KEY = "SelectedMusicTrack";
    private const string VOLUME_KEY = "MusicVolume";

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
    }

    void Start()
    {
        if (audioSource == null)
            return;

        // Doc cai dat da luu
        currentTrackIndex = PlayerPrefs.GetInt(TRACK_KEY, 0);

        float savedVolume = PlayerPrefs.GetFloat(
            VOLUME_KEY, 0.8f
        );

        audioSource.volume = savedVolume;

        // Tao danh sach bai nhac
        SetupDropdown();

        // Ket noi thanh am luong
        SetupVolumeSlider();

        // Phat bai nhac da chon
        PlayTrack(currentTrackIndex);
    }

    void SetupDropdown()
    {
        if (musicDropdown == null)
            return;

        musicDropdown.ClearOptions();

        System.Collections.Generic.List<string> options =
            new System.Collections.Generic.List<string>();

        if (musicTracks == null)
            return;

        foreach (AudioClip clip in musicTracks)
        {
            options.Add(
                clip != null ? clip.name : "Khong co nhac"
            );
        }

        musicDropdown.AddOptions(options);

        if (musicTracks.Length > 0)
        {
            currentTrackIndex = Mathf.Clamp(
                currentTrackIndex,
                0,
                musicTracks.Length - 1
            );

            musicDropdown.SetValueWithoutNotify(
                currentTrackIndex
            );
        }

        musicDropdown.onValueChanged.RemoveListener(PlayTrack);
        musicDropdown.onValueChanged.AddListener(PlayTrack);
    }

    void SetupVolumeSlider()
    {
        if (musicSlider == null)
            return;

        musicSlider.minValue = 0f;
        musicSlider.maxValue = 1f;

        musicSlider.SetValueWithoutNotify(
            audioSource.volume
        );

        musicSlider.onValueChanged.RemoveListener(SetVolume);
        musicSlider.onValueChanged.AddListener(SetVolume);
    }

    public void PlayTrack(int index)
    {
        if (musicTracks == null || musicTracks.Length == 0)
            return;

        if (index < 0 || index >= musicTracks.Length)
            return;

        if (musicTracks[index] == null)
            return;

        currentTrackIndex = index;

        audioSource.clip = musicTracks[index];
        audioSource.Play();

        PlayerPrefs.SetInt(TRACK_KEY, currentTrackIndex);
        PlayerPrefs.Save();
    }

    public void SetVolume(float volume)
    {
        if (audioSource == null)
            return;

        audioSource.volume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat(
            VOLUME_KEY,
            audioSource.volume
        );

        PlayerPrefs.Save();
    }
}
