using System;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;

    private const string LeaderboardID = "global_highscore";

    public bool IsReady { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    async void Start()
    {
        try
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            string playerName =
                await AuthenticationService.Instance.GetPlayerNameAsync();

            IsReady = true;

            Debug.Log("Signed in as: " + playerName);
        }
        catch (Exception e)
        {
            Debug.LogError("Online connection failed: " + e);
        }
    }

    public async Task SubmitScore(int score)
    {
        if (!IsReady)
        {
            Debug.LogWarning("Leaderboard not ready.");
            return;
        }

        try
        {
            await LeaderboardsService.Instance.AddPlayerScoreAsync(
                LeaderboardID,
                score
            );

            Debug.Log("Score submitted: " + score);
        }
        catch (Exception e)
        {
            Debug.LogError("Score submission failed: " + e);
        }
    }

    public async Task LoadTop10(
        LeaderboardRowUI rowPrefab,
        Transform content,
        TMP_Text statusText)
    {
        if (!IsReady)
        {
            statusText.text = "Connecting...";
            return;
        }

        statusText.text = "Loading scores...";

        try
        {
            var response = await LeaderboardsService.Instance.GetScoresAsync(
                LeaderboardID,
                new GetScoresOptions { Limit = 10 }
            );

            foreach (Transform child in content)
            {
                Destroy(child.gameObject);
            }

            if (response.Results.Count == 0)
            {
                statusText.text = "No scores yet!";
                return;
            }

            foreach (var entry in response.Results)
            {
                LeaderboardRowUI row = Instantiate(rowPrefab, content);

                string playerName = entry.PlayerName;

                if (string.IsNullOrEmpty(playerName))
                {
                    playerName = "Player";
                }

                row.SetData(
                    entry.Rank,
                    playerName,
                    entry.Score
                );
            }

            statusText.text = "GLOBAL TOP 10";
        }
        catch (Exception e)
        {
            statusText.text = "Failed to load scores.";

            Debug.LogError("Leaderboard error: " + e);
        }
    }
}
