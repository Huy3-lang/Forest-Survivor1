
using UnityEngine;
using TMPro;

public class GoldManager : MonoBehaviour
{
    [Header("So vang")]
    public int currentGold = 0;

    [Header("Giao dien vang")]
    public TMP_Text goldText;

    void Start()
    {
        UpdateGoldUI();
    }

    public void AddGold(int amount)
    {
        if (amount <= 0)
            return;

        currentGold += amount;
        UpdateGoldUI();

        Debug.Log("Tong vang: " + currentGold);
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0)
            return false;

        if (currentGold < amount)
            return false;

        currentGold -= amount;
        UpdateGoldUI();

        return true;
    }

    public void SetGold(int amount)
    {
        currentGold = Mathf.Max(0, amount);
        UpdateGoldUI();
    }

    public int GetGold()
    {
        return currentGold;
    }

    void UpdateGoldUI()
    {
        if (goldText != null)
        {
            goldText.text = "Vang: " + currentGold;
        }
    }
}
