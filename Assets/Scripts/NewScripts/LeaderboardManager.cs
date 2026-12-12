using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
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
    private const string SavedGuestKey = "OnceMore_GuestUsername";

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

            // 1. Fetch itch.io username (or fall back to Guest)
            string rawName = await GetItchOrGuestNameAsync();
            string cleanName = SanitizeForUnityAuth(rawName);

            // 2. Check current UGS player name (strip Unity's #12345 suffix to compare)
            string existingFull = await AuthenticationService.Instance.GetPlayerNameAsync();
            string existingBase = StripDiscriminator(existingFull);

            if (!string.Equals(existingBase, cleanName, StringComparison.Ordinal))
            {
                existingFull = await AuthenticationService.Instance.UpdatePlayerNameAsync(cleanName);
            }

            ActivePlayerName = StripDiscriminator(existingFull);
            IsReady = true;

            Debug.Log("Signed in and synced leaderboard name as: " + ActivePlayerName);
        }
        catch (Exception e)
        {
            Debug.LogError("Online connection failed: " + e);
        }
    }

    private async Task<string> GetItchOrGuestNameAsync()
    {
        string itchName = "";

#if UNITY_WEBGL && !UNITY_EDITOR
        itchNameTcs = new TaskCompletionSource<string>();
        FetchItchUsername(gameObject.name, nameof(OnItchUsernameReceived));

        // Wait up to 3 seconds for itch.io JS API to respond so startup never hangs
        Task completed = await Task.WhenAny(itchNameTcs.Task, Task.Delay(3000));
        if (completed == itchNameTcs.Task)
        {
            itchName = itchNameTcs.Task.Result;
        }
#endif

        if (!string.IsNullOrWhiteSpace(itchName))
        {
            return itchName;
        }

        // Not logged into itch.io (or running outside WebGL) -> use persistent Guest name
        if (!PlayerPrefs.HasKey(SavedGuestKey))
        {
            string newGuest = "Guest_" + UnityEngine.Random.Range(1000, 9999);
            PlayerPrefs.SetString(SavedGuestKey, newGuest);
            PlayerPrefs.Save();
        }

        return PlayerPrefs.GetString(SavedGuestKey);
    }

    // Called by ItchUser.jslib via SendMessage
    public void OnItchUsernameReceived(string username)
    {
        itchNameTcs?.TrySetResult(username ?? "");
    }

    private string SanitizeForUnityAuth(string rawName)
    {
        // Unity Authentication forbids whitespace and limits names to 50 chars
        string sanitized = Regex.Replace(rawName.Trim(), @"[^a-zA-Z0-9_\-\.]", "_");
        if (string.IsNullOrEmpty(sanitized))
            sanitized = "Guest_" + UnityEngine.Random.Range(1000, 9999);

        if (sanitized.Length > 30)
            sanitized = sanitized.Substring(0, 30);

        return sanitized;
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

                // Strip Unity's #12345 suffix so the clean itch/guest name shows
                string displayName = StripDiscriminator(entry.PlayerName);

                row.SetData(
                    entry.Rank,
                    displayName,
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