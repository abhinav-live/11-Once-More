using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


[System.Serializable]
public class WeightedEntry
{
    public string value;
    public float weight;
}

public class CellScript : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler
{
    [Header("Type Of Cell")]
    public bool IsNumberCell;

    [Header("Lists")]
    public List<WeightedEntry> weightedNumbers;
    public List<WeightedEntry> weightedOperations;


    [Header("Value")]
    public string value;
    public bool isBlackedOut;
    private Image image;

    public Vector2Int GridPos => new Vector2Int(transform.GetSiblingIndex() % 5, transform.GetSiblingIndex() / 5);

    private PathSelector selector;

    void Start()
    {
        image = GetComponent<Image>();
        selector = FindFirstObjectByType<PathSelector>();
    }

    public void Randomise()
    {
        isBlackedOut = false;
        var listToUse = IsNumberCell ? weightedNumbers : weightedOperations;
        value = GetRandomValue(listToUse);
    }
    void Update()
    {
        image.color = isBlackedOut?Color.black:Color.white;
    }

    public void OnPointerDown(PointerEventData eventData)  => selector?.TryStartPath(this);
    public void OnPointerEnter(PointerEventData eventData) => selector?.TryExtendPath(this);


    private string GetRandomValue(List<WeightedEntry> entries)
    {
        float totalWeight = 0f;
        foreach (var entry in entries)
        {
            totalWeight += entry.weight;
        }

        if (totalWeight <= 0f) return null;

        float rndWeightValue = Random.Range(0f, totalWeight);
        float processedWeight = 0f;

        foreach (var entry in entries)
        {
            processedWeight += entry.weight;
            if (rndWeightValue <= processedWeight)
            {
                return entry.value;
            }
        }

        return null;
    }
}