using System.Collections;
using UnityEngine;

// Audycja w radiu: najpierw fragment muzyki, potem lektor
public class RadioBroadcast : MonoBehaviour
{
    [SerializeField] private AudioSource source;

    [Header("Music")]
    [SerializeField] private AudioClip musicClip;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.7f;
    [SerializeField] private float musicDuration = 15f;
    [SerializeField] private float musicFadeDuration = 2.5f;

    [Header("Voice")]
    [SerializeField] private AudioClip voiceClip;
    [SerializeField, Range(0f, 1f)] private float voiceVolume = 1f;

    private Coroutine playing;

    public bool IsPlaying => playing != null;
    public bool IsMusicPlaying { get; private set; }

    // Audycja leci raz na grę
    public void Play()
    {
        if (playing != null || GameState.BroadcastFinished)
            return;

        playing = StartCoroutine(PlayBroadcast());
    }

    // Wyłącza audycję, np. gdy bohaterka idzie spać
    public void Stop()
    {
        if (playing == null)
            return;

        StopCoroutine(playing);
        StartCoroutine(StopSmoothly());
    }

    private IEnumerator PlayBroadcast()
    {
        // Muzyka z menu gra też w scenach, więc na czas audycji ją wyciszamy
        MusicManager.FadeTo(0f, 1f);

        source.clip = musicClip;
        source.volume = 0f;
        source.Play();
        IsMusicPlaying = true;

        yield return Fade(musicVolume, 1f);
        yield return new WaitForSeconds(musicDuration);

        IsMusicPlaying = false;
        yield return Fade(0f, musicFadeDuration);

        source.Stop();
        source.clip = voiceClip;
        source.volume = voiceVolume;
        source.Play();

        yield return new WaitForSeconds(voiceClip.length);

        Finish();
    }

    private IEnumerator StopSmoothly()
    {
        yield return Fade(0f, 1f);

        source.Stop();
        Finish();
    }

    private void Finish()
    {
        IsMusicPlaying = false;
        GameState.FinishBroadcast();
        MusicManager.FadeTo(1f, 2f);
        playing = null;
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
        // Wyjście ze sceny w trakcie audycji
        if (playing != null)
            MusicManager.FadeTo(1f, 1f);
    }
}
