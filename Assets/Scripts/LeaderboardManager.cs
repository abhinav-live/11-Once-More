using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;

    private const string LeaderboardID = "global_highscore";
    private const string SavedGuestKey = "OnceMore_GuestUsername";
    private const string LocalBestKey = "OnceMore_PersonalBest";

    public bool IsReady { get; private set; }
    public string ActivePlayerName { get; private set; }

    private TaskCompletionSource<string> itchNameTcs;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void FetchItchUsername(string gameObjectName, string callbackMethodName);
#endif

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

            // 1. Fetch itch.io username or assign persistent Guest name
            string rawName = await GetItchOrGuestNameAsync();
            string cleanName = SanitizeForUnityAuth(rawName);

            // 2. Sync name with Unity Authentication
            string existingFull = await AuthenticationService.Instance.GetPlayerNameAsync();
            string existingBase = StripDiscriminator(existingFull);

            if (!string.Equals(existingBase, cleanName, StringComparison.Ordinal))
            {
                existingFull = await AuthenticationService.Instance.UpdatePlayerNameAsync(cleanName);
            }

            ActivePlayerName = StripDiscriminator(existingFull);
            IsReady = true;

            // 3. Push local Personal Best if the cloud doesn't have it yet
            int localBest = PlayerPrefs.GetInt(LocalBestKey, 0);
            if (localBest > 0)
            {
                await SubmitScore(localBest);
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Leaderboard init failed: " + e);
        }
    }

#pragma warning disable CS1998
    private async Task<string> GetItchOrGuestNameAsync()
    {
        string itchName = "";

#if UNITY_WEBGL && !UNITY_EDITOR
        itchNameTcs = new TaskCompletionSource<string>();
        FetchItchUsername(gameObject.name, nameof(OnItchUsernameReceived));

        Task completed = await Task.WhenAny(itchNameTcs.Task, Task.Delay(6000));
        if (completed == itchNameTcs.Task)
        {
            itchName = itchNameTcs.Task.Result;
        }
#endif

        if (!string.IsNullOrWhiteSpace(itchName))
            return itchName;

        if (!PlayerPrefs.HasKey(SavedGuestKey))
        {
            string newGuest = "Guest_" + UnityEngine.Random.Range(1000, 9999);
            PlayerPrefs.SetString(SavedGuestKey, newGuest);
            PlayerPrefs.Save();
        }

        return PlayerPrefs.GetString(SavedGuestKey);
    }
#pragma warning restore CS1998

    public void OnItchUsernameReceived(string username)
    {
        itchNameTcs?.TrySetResult(username ?? "");
    }

    private string SanitizeForUnityAuth(string rawName)
    {
        string sanitized = Regex.Replace(rawName.Trim(), @"[^a-zA-Z0-9_\-\.]", "_");
        if (string.IsNullOrEmpty(sanitized))
            sanitized = "Guest_" + UnityEngine.Random.Range(1000, 9999);

        return sanitized.Length > 30 ? sanitized.Substring(0, 30) : sanitized;
    }

    private string StripDiscriminator(string unityPlayerName)
    {
        if (string.IsNullOrEmpty(unityPlayerName))
            return "Player";

        int hashIndex = unityPlayerName.LastIndexOf('#');
        return hashIndex > 0 ? unityPlayerName.Substring(0, hashIndex) : unityPlayerName;
    }

    public async Task SubmitScore(int score)
    {
        if (!IsReady || score <= 0) return;

        try
        {
            // Leaderboard update strategy is "Best score", so Unity keeps the highest
            await LeaderboardsService.Instance.AddPlayerScoreAsync(LeaderboardID, score);
        }
        catch (Exception e)
        {
            Debug.LogError("Score submission failed: " + e);
        }
    }

    public async Task LoadTop5AndPercentile(
        LeaderboardRowUI rowPrefab,
        Transform rowsContainer,
        TMP_Text statusText,
        TMP_Text playerRankSummaryText)
    {
        if (!IsReady)
        {
            if (statusText != null) statusText.text = "CONNECTING...";
            if (playerRankSummaryText != null) playerRankSummaryText.text = "RANK: --  |  PERCENTILE: --";
            return;
        }

        if (statusText != null) statusText.text = "LOADING TOP 5...";

        try
        {
            // 1. Fetch Top 5 Personal Bests + total player count
            LeaderboardScoresPage top5Page = await LeaderboardsService.Instance.GetScoresAsync(
                LeaderboardID,
                new GetScoresOptions { Limit = 5 }
            );

            foreach (Transform child in rowsContainer)
            {
                Destroy(child.gameObject);
            }

            if (top5Page.Results.Count == 0)
            {
                if (statusText != null) statusText.text = "NO SCORES YET";
            }
            else
            {
                if (statusText != null) statusText.text = "TOP 5 PERSONAL BESTS";

                foreach (LeaderboardEntry entry in top5Page.Results)
                {
                    LeaderboardRowUI row = Instantiate(rowPrefab, rowsContainer);
                    string cleanName = StripDiscriminator(entry.PlayerName);
                    bool isMe = !string.IsNullOrEmpty(ActivePlayerName) && cleanName == ActivePlayerName;

                    row.SetData(entry.Rank, cleanName, entry.Score, isMe);
                }
            }

            // 2. Fetch current player's Personal Best entry to compute percentile
            await UpdatePlayerPercentileAsync(top5Page.Total, playerRankSummaryText);
        }
        catch (Exception e)
        {
            if (statusText != null) statusText.text = "FAILED TO LOAD";
            Debug.LogError("Leaderboard error: " + e);
        }
    }

    private async Task UpdatePlayerPercentileAsync(int totalPlayers, TMP_Text summaryText)
    {
        if (summaryText == null) return;

        try
        {
            LeaderboardEntry myEntry = await LeaderboardsService.Instance.GetPlayerScoreAsync(LeaderboardID);

            int humanRank = myEntry.Rank + 1; // Unity ranks are 0-based
            int total = Mathf.Max(totalPlayers, humanRank);

            // Percentile: percentage of players you beat (or Top X% if #1)
            float beatsPercent = total > 1
                ? ((float)(total - humanRank) / (total - 1)) * 100f
                : 100f;

            float topPercent = ((float)humanRank / total) * 100f;

            if (humanRank == 1)
            {
                summaryText.text = $"RANK #1 OF {total}  •  TOP 1% (100TH PERCENTILE)";
            }
            else
            {
                summaryText.text = $"RANK #{humanRank} OF {total}  •  TOP {topPercent:0.#}% (BEATS {beatsPercent:0.#}%)";
            }
        }
        catch (Exception)
        {
            // GetPlayerScoreAsync throws 404 if the player hasn't submitted any score yet
            summaryText.text = $"UNRANKED ({totalPlayers} PLAYERS)  •  FINISH A RUN TO PLACE";
        }
    }
}