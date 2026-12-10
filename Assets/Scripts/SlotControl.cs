using UnityEngine;
using TMPro;


public class SlotControl : MonoBehaviour
{
    [Header("Timer")]
    bool slowtimer = true;
    public float timer = 11;



    [Header("Points and Cost")]
    public PointsControl pointsControl;
    public int RollCost;
    private int lastRollCost = -1; //I want the first roll to be free

    [Header("Display")]
    public TMP_Text TimerDisplay;
    public TMP_Text RollCostDisplay;
    public PathSelector pathSelector;

   



    void Start()
    {
        RollCost = 0;
        RollSlots();  
    }


    void Update()
    {
        Timer();
        TimerDisplay.text = timer.ToString();
        RollCostDisplay.text = RollCost.ToString();

    }

    void RollSlots()
    {
        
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
        //incentivises Rolling on your own
        slowtimer = true;

        RollSlots();
    }



    void Timer()
    {
        if (slowtimer)
        {
            timer -= Time.deltaTime/2;
        }
        else
        {
            timer -= Time.deltaTime;
        }

        if (timer < 0)
        {   
            slowtimer = false;
            RollSlots();  
        }   
    }

    
    void TimerReset()
    {
        timer = 11;
        //lol this is all this function does
    }
    


    void EndGame()
    {
        Time.timeScale = 0;
        timer = 0;
        pathSelector.ClearLines();
        foreach (var cell in FindObjectsByType<CellScript>(FindObjectsSortMode.None)) 
        {
            cell.isBlackedOut = true;
        }

        //load end screen, then main menu or restart
    }
}
