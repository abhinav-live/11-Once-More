using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject leaderboardPanel;

    public TMP_Text yourBestText;

    public LeaderboardRowUI rowPrefab;
    public Transform leaderboardContent;
    public TMP_Text leaderboardStatus;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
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

        yourBestText.text = "YOUR PERSONAL BEST: " + best;

        leaderboardStatus.text = "Loading scores...";

        if (LeaderboardManager.Instance != null)
        {
            await LeaderboardManager.Instance.LoadTop10(
                rowPrefab,
                leaderboardContent,
                leaderboardStatus
            );
        }
        else
        {
            leaderboardStatus.text = "Leaderboard unavailable.";
        }
    }

    public async void RefreshLeaderboard()
    {
        PlayMenuAudio();

        if (LeaderboardManager.Instance != null)
        {
            leaderboardStatus.text = "Refreshing...";

            await LeaderboardManager.Instance.LoadTop10(
                rowPrefab,
                leaderboardContent,
                leaderboardStatus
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
        
        Screen.fullScreen = false; // to get out of fullscreen in itch.io
        //UnityEditor.EditorApplication.isPlaying = false; // turn off the game in unity engine 
        Application.Quit(); // kinda useless for now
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
