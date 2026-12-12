using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject leaderboardPanel;

    [Header("Leaderboard UI")]
    public TMP_Text leaderboardStatus;
    public Transform rowsContainer;
    public LeaderboardRowUI rowPrefab;

    [Header("Player Stats Footer")]
    public TMP_Text yourBestText;
    public TMP_Text yourPercentileText;

    void Start()
    {
        Time.timeScale = 1f;
        ShowMainMenu();

        if (SoundManager.Instance != null)
            SoundManager.Instance.StartMusic();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        leaderboardPanel.SetActive(false);
    }

    public void StartGame()
    {
        PlayMenuAudio();

        if (SoundManager.Instance != null)
            SoundManager.Instance.SwitchToNextTrack();

        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay");
    }

    public async void OpenLeaderboard()
    {
        PlayMenuAudio();

        mainMenuPanel.SetActive(false);
        leaderboardPanel.SetActive(true);

        int best = PlayerPrefs.GetInt("OnceMore_PersonalBest", 0);
        if (yourBestText != null)
            yourBestText.text = "YOUR PERSONAL BEST: " + best.ToString("N0");

        if (LeaderboardManager.Instance != null)
        {
            await LeaderboardManager.Instance.LoadTop5AndPercentile(
                rowPrefab,
                rowsContainer,
                leaderboardStatus,
                yourPercentileText
            );
        }
        else
        {
            if (leaderboardStatus != null) leaderboardStatus.text = "LEADERBOARD UNAVAILABLE";
            if (yourPercentileText != null) yourPercentileText.text = "";
        }
    }

    public async void RefreshLeaderboard()
    {
        PlayMenuAudio();

        if (LeaderboardManager.Instance != null)
        {
            await LeaderboardManager.Instance.LoadTop5AndPercentile(
                rowPrefab,
                rowsContainer,
                leaderboardStatus,
                yourPercentileText
            );
        }
    }

    public void CloseLeaderboard()
    {
        PlayMenuAudio();
        ShowMainMenu();
    }

    public void ExitGame()
    {
        PlayMenuAudio();

#if UNITY_WEBGL && !UNITY_EDITOR
        Screen.fullScreen = false;
#elif UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void PlayMenuAudio()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayClick();
            SoundManager.Instance.StartMusic();
        }
    }
}