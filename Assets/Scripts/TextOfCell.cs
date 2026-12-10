using UnityEngine;
using TMPro;

public class TextOfCell : MonoBehaviour
{
    [SerializeField] private TMP_Text CellText;
    private CellScript cell;

    void Awake()
    {
        if (CellText == null)   
        {
            CellText = GetComponent<TMP_Text>();
            cell = GetComponentInParent<CellScript>();
        }
    }

    void Update()
    {
        if (CellText != null && cell != null)
        {
            CellText.text = cell.value;
        }
        if (cell.isBlackedOut)
        {
            CellText.text = null;
        }
            
    }
}