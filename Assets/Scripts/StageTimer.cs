
using UnityEngine;
using TMPro;
using System.Collections;

public class StageTimer : MonoBehaviour
{
    [Header("Thoi gian")]
    public float stageDuration = 180f;
    public float goldCollectionTime = 2f;

    private float remainingTime;

    [Header("Giao dien")]
    public TMP_Text timerText;
    public TMP_Text stageText;
    public TMP_Text stageCompleteText;
    public GameObject shopPanel;

    [Header("Quan ly quai")]
    public EnemySpawner enemySpawner;

    [Header("Tu dong hut vang")]
    public Transform player;

    [Header("Quan ly Shop")]
    public ShopManager shopManager;

    [Header("Hieu ung chuyen man")]
    [Header("Nut kho vu khi")]
    public GameObject openInventoryButton;
    public ScreenFader screenFader;

    private bool stageEnded = false;
    private int stageNumber = 1;

    void Start()
    {
        Time.timeScale = 1f;
        remainingTime = stageDuration;

        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (stageCompleteText != null)
            stageCompleteText.gameObject.SetActive(false);

        if (shopManager == null)
            shopManager = FindObjectOfType<ShopManager>();

        if (enemySpawner != null)
            enemySpawner.SetStage(stageNumber);

        UpdateTimerUI();
        UpdateStageUI();
    }

    void Update()
    {
        if (stageEnded)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
        {
            remainingTime = 0;
            UpdateTimerUI();
            EndStage();
            return;
        }

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);

        if (timerText != null)
        {
            timerText.text =
                minutes.ToString("00") + ":" +
                seconds.ToString("00");
        }
    }

    void UpdateStageUI()
    {
        if (stageText != null)
            stageText.text = "MAN " + stageNumber;
    }

    void CollectAllGold()
    {
        if (player == null)
        {
            Debug.LogWarning("Chua gan Player de hut vang!");
            return;
        }

        GoldPickup[] goldPickups =
            FindObjectsOfType<GoldPickup>();

        foreach (GoldPickup gold in goldPickups)
        {
            if (gold != null)
                gold.FlyToPlayer(player);
        }
    }

    void EndStage()
    {
        if (stageEnded)
            return;

        stageEnded = true;

        // DUNG SPAWN VA XOA TAT CA QUAI
        if (enemySpawner != null)
        {
            enemySpawner.StopSpawningAndClearEnemies();
        }

        if (stageCompleteText != null)
        {
            stageCompleteText.text = "QUA MAN!";
            stageCompleteText.gameObject.SetActive(true);
        }

        CollectAllGold();

        StartCoroutine(ShowShopAfterCollection());
    }

    IEnumerator ShowShopAfterCollection()
    {
        yield return new WaitForSeconds(goldCollectionTime);

        if (stageCompleteText != null)
            stageCompleteText.gameObject.SetActive(false);

        if (screenFader != null)
            yield return StartCoroutine(screenFader.FadeOut());

        if (shopManager != null)
            shopManager.OpenShop();

        if (shopPanel != null)
            shopPanel.SetActive(true);

        if (openInventoryButton != null)
            openInventoryButton.SetActive(false);

        if (screenFader != null)
            yield return StartCoroutine(screenFader.FadeIn());

        Time.timeScale = 0f;
    }

    public void ContinueToNextStage()
    {
        if (!stageEnded)
            return;

        stageNumber++;

        remainingTime = stageDuration;
        stageEnded = false;

        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (openInventoryButton != null)
            openInventoryButton.SetActive(true);

        if (stageCompleteText != null)
            stageCompleteText.gameObject.SetActive(false);

        if (enemySpawner != null)
        {
            enemySpawner.SetStage(stageNumber);
            enemySpawner.enabled = true;
        }

        UpdateTimerUI();
        UpdateStageUI();

        Time.timeScale = 1f;

        if (screenFader != null)
            StartCoroutine(screenFader.FadeIn());

        Debug.Log("Bat dau man " + stageNumber);
    }
}
