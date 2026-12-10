using UnityEngine;
using TMPro;

public class PointsControl : MonoBehaviour
{
    [Header("Total Points")]
    public int TotalPoints;
    public int Points;

    [Header("Bonus Point Upgarde")]
    public int bonusPointUpgradePercent;
    public int bonusPointUpgradeCost;

    [Header("Display Points")]
    public TMP_Text TotalPointsText;
    public TMP_Text PointsText;
    public TMP_Text bonusPointUpgradePercentText;
    public TMP_Text bonusPointUpgradeCostText;


    void Start()
    {
        
    }

   
    void Update()
    {
        TotalPointsText.text = TotalPoints.ToString();
        PointsText.text = Points.ToString();
        bonusPointUpgradePercentText.text = bonusPointUpgradePercent.ToString();
        bonusPointUpgradeCostText.text = bonusPointUpgradeCost.ToString();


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

    public void AddPoints(int selectedCells)
    {
        int point;

        //Getting intial point
        if (selectedCells == 3)
        {
            point = 15;
        }
        else if (selectedCells == 5)
        {
            point = 40;
        }
        else if (selectedCells == 7)
        {
            point = 100;
        }
        else if (selectedCells == 9)
        {
            point = 250;
        }
        else if (selectedCells >= 11)
        {
            point = 100 + selectedCells * 25;
        }
        else{point = 0;}

        point += point*bonusPointUpgradePercent/100;

        Points += point;
        TotalPoints += point;

    }
}
