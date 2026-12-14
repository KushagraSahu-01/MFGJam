
using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource secondMusicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music Clips")]
    [SerializeField] private AudioClip idleLoop;
    [SerializeField] private AudioClip songIntro;
    [SerializeField] private AudioClip songLoop;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip buttonHover;
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip cardFlip;
    [SerializeField] private AudioClip timerStart;
    [SerializeField] private AudioClip timerEnd;
    [SerializeField] private AudioClip win;
    [SerializeField] private AudioClip lose;
    [SerializeField] private AudioClip gameOver;

    [Header("Settings")]
    [SerializeField] private float musicVolume = 1f;

    private Coroutine sequenceRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();

        if (secondMusicSource == null)
            secondMusicSource = gameObject.AddComponent<AudioSource>();

        if (musicSource != null)
        {
            musicSource.playOnAwake = false;
            musicSource.loop = true;
        }

        secondMusicSource.playOnAwake = false;
        secondMusicSource.loop = true;

        if (sfxSource != null)
            sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        PlayIdleLoop();
    }

    public void PlayIdleLoop()
    {
        StopSequence();
        PlayMusicImmediately(idleLoop, true);
    }

    public void PlayGameplaySequence()
    {
        StopSequence();
        sequenceRoutine = StartCoroutine(PlaySequence(songIntro, songLoop));
    }

    public void PlayLoseSequence()
    {
        StopSequence();
        sequenceRoutine = StartCoroutine(PlaySequence(songIntro, idleLoop));
    }

    private IEnumerator PlaySequence(AudioClip intro, AudioClip loop)
    {
        PlayMusicImmediately(intro, false);

        if (intro != null)
            yield return new WaitForSecondsRealtime(intro.length);

        PlayMusicImmediately(loop, true);
        sequenceRoutine = null;
    }

    private void PlayMusicImmediately(AudioClip clip, bool shouldLoop)
    {
        if (musicSource != null)
            musicSource.Stop();

        if (secondMusicSource != null)
            secondMusicSource.Stop();

        if (clip == null)
            return;

        if (musicSource == null)
            return;

        musicSource.clip = clip;
        musicSource.loop = shouldLoop;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    private void StopSequence()
    {
        if (sequenceRoutine != null)
        {
            StopCoroutine(sequenceRoutine);
            sequenceRoutine = null;
        }
    }

    public void PlaySFX(string soundName)
    {
        if (sfxSource == null)
            return;

        AudioClip clip = null;

        switch (soundName)
        {
            case "ButtonHover":
                clip = buttonHover;
                break;

            case "ButtonClick":
                clip = buttonClick;
                break;

            case "CardFlip":
                clip = cardFlip;
                break;

            case "TimerStart":
                clip = timerStart;
                break;

            case "TimerEnd":
                clip = timerEnd;
                break;

            case "Win":
                clip = win;
                break;

            case "Lose":
                clip = lose;
                break;

            case "GameOver":
                clip = gameOver;
                break;
        }

        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }
}
