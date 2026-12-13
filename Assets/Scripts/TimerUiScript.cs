using UnityEngine;
using UnityEngine.UI;

public class TimerUiScript : MonoBehaviour
{
    public SlotControl slotControl;
    public Slider TimerUI;



    void Update()
    {
        TimerUI.value = slotControl.timer;
    }
}
