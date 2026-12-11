
using System.Collections;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource timerSource;

    [Header("Pause Music Effect")]
    [Range(0f, 1f)]
    public float pauseVolumeMultiplier = 0.35f;

    [Range(0.1f, 1f)]
    public float pausePitchMultiplier = 0.75f;

    private float normalMusicVolume;
    private float normalMusicPitch;

    [Header("Background Music - 3 Tracks")]
    public AudioClip[] musicTracks = new AudioClip[3];
    public AudioClip gameOverMusic;

    [Header("Sound Effects")]
    public AudioClip buttonClick;
    public AudioClip successSound;
    public AudioClip rerollSound;
    public AudioClip gameOverSound;
    public AudioClip newRecordSound;
    public AudioClip timerTickSound;

    private int currentTrack = 0;
    private Coroutine musicRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        normalMusicVolume = musicSource.volume;
        normalMusicPitch = musicSource.pitch;
    }

    public void StartMusic()
    {
        if (musicSource == null || musicTracks == null || musicTracks.Length == 0)
            return;

        if (musicRoutine != null)
        {
            if (musicSource.isPlaying)
                return;

            StopCoroutine(musicRoutine);
        }

        musicRoutine = StartCoroutine(PlayMusicLoop());
    }

    public void SwitchToNextTrack()
    {
        SetPausedAudio(false);
        StopMusic();

        if (musicSource == null || musicTracks == null || musicTracks.Length == 0)
            return;

        musicSource.loop = false;

        musicRoutine = StartCoroutine(PlayMusicLoop());
    }

    public void PlayGameOverMusic()
    {
        SetPausedAudio(false);
        StopMusic();

        if (musicSource == null || gameOverMusic == null)
            return;

        musicSource.clip = gameOverMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    IEnumerator PlayMusicLoop()
    {
        while (musicTracks.Length > 0)
        {
            AudioClip track = musicTracks[currentTrack];

            currentTrack++;

            if (currentTrack >= musicTracks.Length)
                currentTrack = 0;

            if (track == null)
            {
                yield return null;
                continue;
            }

            musicSource.clip = track;
            musicSource.loop = false;
            musicSource.Play();

            while (musicSource.isPlaying)
            {
                yield return null;
            }
        }
    }

    public void StopMusic()
    {
        if (musicRoutine != null)
        {
            StopCoroutine(musicRoutine);
            musicRoutine = null;
        }

        if (musicSource != null)
            musicSource.Stop();
    }

    void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    public void PlayClick()
    {
        PlaySFX(buttonClick);
    }

    public void PlaySuccess()
    {
        PlaySFX(successSound);
    }

    public void PlayReroll()
    {
        PlaySFX(rerollSound);
    }

    public void PlayGameOver()
    {
        PlaySFX(gameOverSound);
    }

    public void PlayNewRecord()
    {
        PlaySFX(newRecordSound);
    }

    public void PlayTimerTick()
    {
        if (timerSource == null || timerTickSound == null)
            return;

        timerSource.Stop();
        timerSource.clip = timerTickSound;
        timerSource.loop = false;
        timerSource.Play();
    }

    public void StopTimerTick()
    {
        if (timerSource != null)
            timerSource.Stop();
    }

    public void SetPausedAudio(bool paused)
    {
        if (musicSource == null)
            return;

        if (paused)
        {
            musicSource.volume = normalMusicVolume * pauseVolumeMultiplier;
            musicSource.pitch = normalMusicPitch * pausePitchMultiplier;
        }
        else
        {
            musicSource.volume = normalMusicVolume;
            musicSource.pitch = normalMusicPitch;
        }
    }
}
