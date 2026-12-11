using UnityEngine;
using TMPro;


public class SlotControl : MonoBehaviour
{
    [Header("Timer")]
    bool slowtimer = true;
    public float timer = 11;
    private int lastTimerSoundSecond = -1;


    [Header("Points and Cost")]
    public PointsControl pointsControl;
    public int RollCost;
    private int lastRollCost = -1; //I want the first roll to be free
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
        RollSlots();  
    }


    void Update()
    {
        if (gameEnded) return;

        Timer();

        int secondsLeft = Mathf.CeilToInt(timer);

        if (secondsLeft <= 3 && secondsLeft > 0 && secondsLeft != lastTimerSoundSecond)
        {
            SoundManager.Instance?.PlayTimerTick();
            lastTimerSoundSecond = secondsLeft;
        }

        TimerDisplay.text = timer.ToString();
        RollCostDisplay.text = RollCost.ToString();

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

        //incentivises Rolling on your own
        slowtimer = true;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayReroll(); 
        }


        RollSlots();
    }



    void Timer()
    {
        if (slowtimer)
            timer -= Time.deltaTime / 2;
        else
            timer -= Time.deltaTime;

        if (timer < 0)
        {
            slowtimer = false;

            if (pointsControl.Points - RollCost >= 0)
                SoundManager.Instance?.PlayReroll();

            RollSlots();
        }
    }

    
    void TimerReset()
    {
        timer = 11;
        lastTimerSoundSecond = -1;
        //lol this is all this function does
    }
    


    void EndGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        bool isNewRecord = pointsControl.SavePersonalBest();

        Time.timeScale = 0;
        timer = 0;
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

        //load end screen, then main menu or restart
    }
}
