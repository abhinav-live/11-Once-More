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
    private int bonusPointUpgradeCostIncrement = 11;
    private int upgradeNumber = 0;

    [Header("Display Points")]
    public TMP_Text TotalPointsText;
    public TMP_Text PointsText;
    public TMP_Text bonusPointUpgradePercentText;
    public TMP_Text bonusPointUpgradeCostText;

    [Header("Personal Best")]
    public int PersonalBest;
    public TMP_Text PersonalBestText;

    private const string PersonalBestKey = "OnceMore_PersonalBest";

    void Start()
    {
        ResetRunScore();
        PersonalBest = PlayerPrefs.GetInt(PersonalBestKey, 0);
        UpdateDisplay();
    }

   
    void Update()
    {
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (TotalPointsText != null)
        { TotalPointsText.text = "Total Points : " + TotalPoints.ToString(); }

        if (PointsText != null)
        { PointsText.text ="Points : " + Points.ToString(); }

        if (bonusPointUpgradePercentText != null)
        {
            bonusPointUpgradePercentText.text = "+"+ bonusPointUpgradePercent.ToString()+ "%";
        }

        if (bonusPointUpgradeCostText != null)
        {
            bonusPointUpgradeCostText.text = "Cost : " + bonusPointUpgradeCost.ToString();
        }

        if (PersonalBestText != null)
        {
            PersonalBestText.text = "PERSONAL BEST : " + PersonalBest;
        }
    }

    public bool SavePersonalBest()
    {
        if (TotalPoints > PersonalBest)
        {
            PersonalBest = TotalPoints;

            PlayerPrefs.SetInt(PersonalBestKey, PersonalBest);
            PlayerPrefs.Save();

            

            UpdateDisplay();

            return true;
        }

        return false;
    }

    public void ResetRunScore()
    {
        TotalPoints = 0;
        Points = 0;
        bonusPointUpgradePercent = 0;
        bonusPointUpgradeCost = 11;
        bonusPointUpgradeCostIncrement = 11;
        upgradeNumber = 0;
        UpdateDisplay();

    }

    public void BonusUpgrade()
    {
        
        bonusPointUpgradeCostIncrement = 11 * (Mathf.RoundToInt(11 + upgradeNumber + (float)TotalPoints/1000)/11);
        

        if (Points >= bonusPointUpgradeCost)
        {
            bonusPointUpgradePercent += 11;
            Points -= bonusPointUpgradeCost;
            bonusPointUpgradeCost += bonusPointUpgradeCostIncrement;
            upgradeNumber += 1;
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
