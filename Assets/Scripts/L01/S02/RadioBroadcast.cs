using System.Collections;
using UnityEngine;

// Audycja w radiu: fragment muzyki, lektor, a potem zapowiedziany utwór aż do snu
public class RadioBroadcast : MonoBehaviour
{
    [SerializeField] private AudioSource source;

    [Header("Intro Music")]
    [SerializeField] private AudioClip introClip;
    [SerializeField, Range(0f, 1f)] private float introVolume = 1f;
    [SerializeField] private float introDuration = 15f;
    [SerializeField] private float introFadeDuration = 2.5f;

    [Header("Voice")]
    [SerializeField] private AudioClip voiceClip;
    [SerializeField, Range(0f, 1f)] private float voiceVolume = 1f;

    [Header("Closing Music")]
    [SerializeField] private AudioClip closingClip;
    [SerializeField, Range(0f, 1f)] private float closingVolume = 0.8f;

    private Coroutine routine;

    public bool IsPlaying { get; private set; }
    public bool IsMusicPlaying { get; private set; }

    private void Start()
    {
        // Powrót z mapy: utwór po lektorze gra dalej aż do snu
        if (GameState.BroadcastFinished && !GameState.HasSlept)
        {
            Begin();
            routine = StartCoroutine(PlayClosingMusic());
        }
    }

    // Audycja z lektorem leci raz na grę
    public void Play()
    {
        if (IsPlaying || GameState.BroadcastFinished)
            return;

        Begin();
        routine = StartCoroutine(PlayBroadcast());
    }

    // Wyłącza radio, gdy bohaterka idzie spać
    public void Stop()
    {
        if (!IsPlaying)
            return;

        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(StopSmoothly());
    }

    private void Begin()
    {
        IsPlaying = true;

        // Muzyka z menu gra też w scenach, więc gdy gra radio, ją wyciszamy
        MusicManager.FadeTo(0f, 1f);
    }

    private IEnumerator PlayBroadcast()
    {
        StartClip(introClip, 0f, false);
        IsMusicPlaying = true;

        yield return Fade(introVolume, 1f);
        yield return new WaitForSeconds(introDuration);

        IsMusicPlaying = false;
        yield return Fade(0f, introFadeDuration);

        StartClip(voiceClip, voiceVolume, false);
        yield return new WaitForSeconds(voiceClip.length);

        // Od teraz można zabrać radio i wyjść z pokoju
        GameState.FinishBroadcast();

        yield return PlayClosingMusic();
    }

    private IEnumerator PlayClosingMusic()
    {
        StartClip(closingClip, 0f, true);
        IsMusicPlaying = true;

        yield return Fade(closingVolume, 1.5f);
    }

    private IEnumerator StopSmoothly()
    {
        yield return Fade(0f, 1f);

        source.Stop();
        IsPlaying = false;
        IsMusicPlaying = false;
        MusicManager.FadeTo(1f, 2f);
    }

    private void StartClip(AudioClip clip, float volume, bool loop)
    {
        source.Stop();
        source.clip = clip;
        source.volume = volume;
        source.loop = loop;
        source.Play();
    }

    private IEnumerator Fade(float target, float duration)
    {
        float start = source.volume;

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            source.volume = Mathf.Lerp(start, target, time / duration);
            yield return null;
        }

        source.volume = target;
    }

    private void OnDestroy()
    {
        // Wyjście ze sceny, gdy radio jeszcze gra
        if (IsPlaying)
            MusicManager.FadeTo(1f, 1f);
    }
}
