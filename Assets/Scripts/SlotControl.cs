using UnityEngine;
using TMPro;

public class SlotControl : MonoBehaviour
{
    [Header("Timer")]
    public float maxTime = 11f;
    public float timer = 11f;
    public float timerSpeedMultiplier = 0.5f; // 0.5 = slow (manual roll), 1.0 = normal, fast (11 found)
    private int lastTimerSoundSecond = -1;

    [Header("Points and Cost")]
    public PointsControl pointsControl;
    public int RollCost;
    private int lastRollCost = -1; // First roll is free
    private bool gameEnded = false;

    [Header("Display")]
    public TMP_Text TimerDisplay;
    public TMP_Text RollCostDisplay;
    public PathSelector pathSelector;
    public GameUIController gameUI;

    void Start()
    {
        Time.timeScale = 1f;
        gameEnded = false;

        RollCost = 0;
        timerSpeedMultiplier = 0.5f;
        RollSlots();
    }

    void Update()
    {
        if (gameEnded) return;

        UpdateTimer();

        // Clamp to 0 so the UI never briefly displays "-0.0" on the reset frame
        float displayTime = Mathf.Max(0f, timer);
        int secondsLeft = Mathf.CeilToInt(displayTime);
        if (secondsLeft >= 5){SoundManager.Instance.StopTimerTick();}
        if (secondsLeft <= 3 && secondsLeft > 0 && secondsLeft != lastTimerSoundSecond)
        {
            SoundManager.Instance?.PlayTimerTick();
            lastTimerSoundSecond = secondsLeft;
            timerSpeedMultiplier = 1;
        }

        if (TimerDisplay != null)
            TimerDisplay.text = displayTime.ToString("F1"); // Clean 1-decimal format (e.g., "10.5")

        if (RollCostDisplay != null)
            RollCostDisplay.text = "RollCost : " + RollCost.ToString();
    }

    void RollSlots()
    {
        if (gameEnded) return;

        SoundManager.Instance?.StopTimerTick();

        if (pointsControl.Points - RollCost < 0)
        {
            EndGame();
            return;
        }

        TimerReset();
        pathSelector.ClearLines();

        pointsControl.Points -= RollCost;
        RollCostIncrease();

        foreach (var cell in FindObjectsByType<CellScript>(FindObjectsSortMode.None))
        {
            cell.Randomise();
        }
    }

    void RollCostIncrease()
    {
        if (RollCost == lastRollCost)
        {
            RollCost += 11;
        }
        else
        {
            lastRollCost = RollCost;
        }
    }

    public void RollSlotsBySlot()
    {
        if (gameEnded) return;

        // Incentivises rolling manually with time slow
        timerSpeedMultiplier = 0.5f;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayReroll();
        }

        RollSlots();
    }

    void UpdateTimer()
    {
        timer -= Time.deltaTime * timerSpeedMultiplier;

        if (timer <= 0f)
        {
            // Forced auto-roll resets speed back to normal 1x
            timerSpeedMultiplier = 1f;

            if (pointsControl.Points - RollCost >= 0)
                SoundManager.Instance?.PlayReroll();

            RollSlots();
        }
    }

    public void TimerReset()
    {
        timer = maxTime;
        lastTimerSoundSecond = -1;
    }

    public void TimerResetOn11Found()
    {
        
        timerSpeedMultiplier = 1.5f;
        TimerReset();
    }

    void EndGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        bool isNewRecord = pointsControl.SavePersonalBest();

        // Submit score to Unity Gaming Services Leaderboard
        if (LeaderboardManager.Instance != null)
        {
            _ = LeaderboardManager.Instance.SubmitScore(pointsControl.TotalPoints);
        }

        Time.timeScale = 0f;
        timer = 0f;
        pathSelector.ClearLines();

        foreach (var cell in FindObjectsByType<CellScript>(FindObjectsSortMode.None))
        {
            cell.isBlackedOut = true;
        }

        if (gameUI != null)
        {
            gameUI.ShowGameOver(
                pointsControl.TotalPoints,
                pointsControl.PersonalBest,
                isNewRecord
            );
        }
    }
}