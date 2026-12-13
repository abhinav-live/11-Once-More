using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PathSelector : MonoBehaviour
{
    public SlotControl slotControl;
    public PointsControl pointsControl;

    [Header("Lines")]
    public RectTransform lineContainer;
    public float lineThickness = 18f;
    public Color normalLineColor = new Color(1f, 0.33f, 0.53f);  //This color will change if i have time left
    public Color elevenLineColor = new Color(0.17f, 0.89f, 0.59f); //This color will change if i have time left

    List<CellScript> cells = new List<CellScript>();
    List<Image> lines = new List<Image>();
    bool dragging;

    void Update()
    {
        if (!dragging) return;

        bool released = false;

        if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            released = true;
        }
        else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
        {
            released = true;
        }

        if (released)
        {
            dragging = false;
            CheckAnswer();
        }
    }

    public void TryStartPath(CellScript cell)
    {
        if (cell.isBlackedOut || !cell.IsNumberCell) return;

        dragging = true;
        cells.Clear();
        cells.Add(cell);
        RedrawLines();
    }

    public void TryExtendPath(CellScript cell)
    {
        if (!dragging || cells.Count == 0) return;

        if (cells.Count >= 2 && cell == cells[cells.Count - 2])
        {
            cells.RemoveAt(cells.Count - 1);
            RedrawLines();
            return;
        }

        CellScript last = cells[cells.Count - 1];

        if (cell.isBlackedOut || cells.Contains(cell)) return;
        if (cell.IsNumberCell == last.IsNumberCell) return;
        if (!IsNextTo(last, cell)) return;

        cells.Add(cell);
        RedrawLines();
    }

    bool IsNextTo(CellScript a, CellScript b)
    {
        Vector2Int d = a.GridPos - b.GridPos;
        return Mathf.Abs(d.x) + Mathf.Abs(d.y) == 1;
    }

    void RedrawLines()
    {
        int count = Mathf.Max(0, cells.Count - 1);

        while (lines.Count < count)
        {
            GameObject obj = new GameObject("Line", typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(lineContainer, false);

            Image img = obj.GetComponent<Image>();
            img.raycastTarget = false;

            RectTransform rt = img.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);

            lines.Add(img);
        }

        bool isEleven = cells.Count >= 3 && cells.Count % 2 == 1 && CalcTotal() == 11;
        Color lineColor = isEleven ? elevenLineColor : normalLineColor;

        for (int i = 0; i < lines.Count; i++)
        {
            if (i >= count)
            {
                lines[i].gameObject.SetActive(false);
                continue;
            }

            lines[i].gameObject.SetActive(true);
            lines[i].color = lineColor;

            Vector2 start = lineContainer.InverseTransformPoint(cells[i].transform.position);
            Vector2 end = lineContainer.InverseTransformPoint(cells[i + 1].transform.position);
            Vector2 diff = end - start;

            RectTransform rt = lines[i].rectTransform;
            rt.anchoredPosition = (start + end) * 0.5f;
            rt.sizeDelta = new Vector2(diff.magnitude + lineThickness * 0.5f, lineThickness);
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);
        }
    }

    void CheckAnswer()
    {
        if (cells.Count >= 3 && cells.Count % 2 == 1 && CalcTotal() == 11)
        {
            foreach (var cell in cells)
            {
                cell.isBlackedOut = true;
            }

            pointsControl.AddPoints(cells.Count);

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySuccess();
            }


            slotControl.TimerResetOn11Found();
        }

        

        cells.Clear();
        RedrawLines();
    }

    int CalcTotal()
    {
        int total = int.Parse(cells[0].value);

        for (int i = 1; i < cells.Count; i += 2)
        {
            string op = cells[i].value;
            int num = int.Parse(cells[i + 1].value);

            if (op == "+") total += num;
            else if (op == "-") total -= num;
            else if (op == "x" || op == "×" || op == "*") total *= num;
        }

        return total;

        // add show total above the mouse all the time (when draggin)
    }

    public void ClearLines()
    {
        dragging = false;
        cells.Clear();
        RedrawLines();
    }
}