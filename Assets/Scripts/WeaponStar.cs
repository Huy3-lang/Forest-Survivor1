
using UnityEngine;

public class WeaponStar : MonoBehaviour
{
    [Header("Thong tin vu khi")]
    public string itemId;

    [Range(0, 3)]
    public int starLevel = 0;

    public float GetAttackSpeedMultiplier()
    {
        return 1f + starLevel * 0.2f;
    }

    public int GetBuffPercent()
    {
        return starLevel * 20;
    }

    public string GetBuffDescription()
    {
        if (starLevel == 0)
            return "Chua co buff";

        string buffType = itemId.ToLower() == "sword"
            ? "toc danh"
            : "toc ban";

        return "+" + GetBuffPercent() + "% " + buffType;
    }

    public void SetStarLevel(int level)
    {
        starLevel = Mathf.Clamp(level, 0, 3);
    }
}
