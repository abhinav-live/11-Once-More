using UnityEngine;
using TMPro;

public class LeaderboardRowUI : MonoBehaviour
{
    [Header("Text References")]
    public TMP_Text rankText;
    public TMP_Text playerNameText;
    public TMP_Text scoreText;

    [Header("Highlight Current Player (Optional)")]
    public Color normalTextColor = Color.white;
    public Color currentPlayerColor = new Color(0.17f, 0.89f, 0.59f); // Emerald green

    public void SetData(int rank, string playerName, double score)
    {
        // Unity Leaderboards ranks are 0-indexed (0 = 1st place)
        if (rankText != null)
            rankText.text = "#" + (rank + 1);

        if (playerNameText != null)
            playerNameText.text = playerName;

        if (scoreText != null)
            scoreText.text = score.ToString("N0");

        // Highlight the row if it belongs to the active local player
        bool isLocalPlayer = LeaderboardManager.Instance != null &&
                             !string.IsNullOrEmpty(LeaderboardManager.Instance.ActivePlayerName) &&
                             playerName == LeaderboardManager.Instance.ActivePlayerName;

        Color rowColor = isLocalPlayer ? currentPlayerColor : normalTextColor;

        if (rankText != null) rankText.color = rowColor;
        if (playerNameText != null) playerNameText.color = rowColor;
        if (scoreText != null) scoreText.color = rowColor;
    }
}