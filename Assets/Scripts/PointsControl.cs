using UnityEngine;

public class PointsControl : MonoBehaviour
{
    [Header("Total Points")]
    public int TotalPoints;
    public int Points;

    [Header("Bonus Point Upgarde")]
    public int bonusPointUpgradePercent;
    public int bonusPointUpgradeCost;



    void Start()
    {
        
    }

   
    void Update()
    {
        
    }

    public void BonusUpgrade()
    {
        if (Points >= bonusPointUpgradeCost)
        {
            bonusPointUpgradePercent += 11;
            Points -= bonusPointUpgradeCost;
            bonusPointUpgradeCost += 11;
        }
    }
}
