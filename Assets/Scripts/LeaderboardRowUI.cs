using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LeaderboardRowUI : MonoBehaviour
{
    [Header("Text Elements")]
    public TMP_Text rankText;
    public TMP_Text playerNameText;
    public TMP_Text scoreText;

    [Header("Optional Row Background")]
    public Image backgroundImage;
    public Color defaultRowColor = new Color(0.12f, 0.12f, 0.18f, 0.9f);
    public Color myRowColor = new Color(0.15f, 0.35f, 0.28f, 0.95f);

    [Header("Text Colors")]
    public Color goldColor = new Color(1f, 0.84f, 0.25f);
    public Color silverColor = new Color(0.82f, 0.86f, 0.92f);
    public Color bronzeColor = new Color(0.85f, 0.55f, 0.32f);
    public Color standardTextColor = Color.white;
    public Color myTextColor = new Color(0.17f, 0.89f, 0.59f);

    public void SetData(int zeroBasedRank, string playerName, double score, bool isCurrentPlayer)
    {
        int displayRank = zeroBasedRank + 1;

        if (rankText != null)
            rankText.text = "#" + displayRank;

        if (playerNameText != null)
            playerNameText.text = isCurrentPlayer ? $"{playerName} (YOU)" : playerName;

        if (scoreText != null)
            scoreText.text = score.ToString("N0");

        if (backgroundImage != null)
            backgroundImage.color = isCurrentPlayer ? myRowColor : defaultRowColor;

        Color accent = standardTextColor;
        if (isCurrentPlayer) accent = myTextColor;
        else if (displayRank == 1) accent = goldColor;
        else if (displayRank == 2) accent = silverColor;
        else if (displayRank == 3) accent = bronzeColor;

        if (rankText != null) rankText.color = accent;
        if (playerNameText != null) playerNameText.color = isCurrentPlayer ? myTextColor : standardTextColor;
        if (scoreText != null) scoreText.color = accent;
    }
}