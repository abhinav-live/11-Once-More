using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WeightedEntry
{
    public string value;
    public float weight;
}

public class CellScript : MonoBehaviour
{
    [Header("Type Of Cell")]
    public bool IsNumberCell;

    [Header("Lists")]
    public List<WeightedEntry> weightedNumbers;
    public List<WeightedEntry> weightedOperations;

    [Header("Value")]
    public string value;

    public void Randomise()
    {
        var listToUse = IsNumberCell ? weightedNumbers : weightedOperations;
        value = GetRandomValue(listToUse);
    }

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