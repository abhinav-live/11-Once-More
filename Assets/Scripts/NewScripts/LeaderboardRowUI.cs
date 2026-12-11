using UnityEngine;
using TMPro;

public class LeaderboardRowUI : MonoBehaviour
{

    public TMP_Text rankText;
    public TMP_Text playerNameText;
    public TMP_Text scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetData(int rank, string playerName, double score)
    {
        rankText.text = "#" + rank;
        playerNameText.text = playerName;
        scoreText.text = score.ToString("N0");
    }
}
