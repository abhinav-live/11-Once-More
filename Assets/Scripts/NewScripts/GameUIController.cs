using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class GameUIController : MonoBehaviour
{

    public GameObject gameOverPanel;

    public TMP_Text finalScoreText;
    public TMP_Text personalBestText;
    public TMP_Text newRecordText;

    public LeaderboardRowUI rowPrefab;
    public Transform leaderboardContent;
    public TMP_Text leaderboardStatus;




    void Start()
    {
        Time.timeScale = 1f;

        gameOverPanel.SetActive(false);
    }

    void Update()
    {

    }


    public void ResumeGame()
    {
        Time.timeScale = 1f;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetPausedAudio(false);
        }
    }

    public void ShowGameOver(int score, int best, bool isNewRecord)
    {
        StartCoroutine(GameOverSequence(score, best, isNewRecord));
    }

    IEnumerator GameOverSequence(int score, int best, bool isNewRecord)
    {

        finalScoreText.text = "FINAL SCORE: " + score;
        personalBestText.text = "PERSONAL BEST: " + best;

        newRecordText.gameObject.SetActive(isNewRecord);

        gameOverPanel.SetActive(false);

        float soundLength = 0f;

        if (SoundManager.Instance != null)
        {
            if (isNewRecord)
            {
                SoundManager.Instance.PlayNewRecord();

                if (SoundManager.Instance.newRecordSound != null)
                    soundLength = SoundManager.Instance.newRecordSound.length;
            }
            else
            {
                SoundManager.Instance.PlayGameOver();

                if (SoundManager.Instance.gameOverSound != null)
                    soundLength = SoundManager.Instance.gameOverSound.length;
            }

            yield return new WaitForSecondsRealtime(soundLength);

            SoundManager.Instance.PlayGameOverMusic();
        }

        gameOverPanel.SetActive(true);

        LoadLeaderboard(score);
    }

    async void LoadLeaderboard(int score)
    {
        if (LeaderboardManager.Instance != null)
        {
            leaderboardStatus.text = "Uploading score...";

            await LeaderboardManager.Instance.SubmitScore(score);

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
        if (LeaderboardManager.Instance != null)
        {
            await LeaderboardManager.Instance.LoadTop10(
                rowPrefab,
                leaderboardContent,
                leaderboardStatus
            );
        }
    }

    public void RestartGame()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.SwitchToNextTrack();

        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay");
    }

    public void ReturnToMainMenu()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.SwitchToNextTrack();

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void PlayButtonClick()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayClick();
    }

    

    public void ResumeButton()
    {
        PlayButtonClick();
        ResumeGame();
    }

    public void RestartButton()
    {
        PlayButtonClick();
        RestartGame();
    }

    public void MainMenuButton()
    {
        PlayButtonClick();
        ReturnToMainMenu();
    }
}
