using UnityEngine;


public class SlotControl : MonoBehaviour
{
    [Header("Timer")]
    bool slowtimer = true;
    public float timer = 11;



    [Header("Points and Cost")]
    public PointsControl pointsControl;
    public int RollCost;
    private int lastRollCost = 0;

   



    void Start()
    {
        RollCost = 0;
        RollSlots();  
    }


    void Update()
    {
        Timer();
    }

    void RollSlots()
    {
        if (pointsControl.Points - RollCost < 0)
        {
            EndGame();
            return;
        }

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

        if (timer <= 0)
        {
            RollSlots();
            TimerReset();
            slowtimer = false;
        }   
    }

    void TimerReset()
    {
        timer = 11;
    }
    


    void EndGame()
    {
        
    }
}
