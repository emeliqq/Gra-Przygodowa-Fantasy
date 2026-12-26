using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    private AudioSource source;
    private float baseVolume;
    private Coroutine fading;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            source = GetComponent<AudioSource>();

            if (source != null)
                baseVolume = source.volume;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // level: 0 = cisza, 1 = zwykła głośność muzyki
    public static void FadeTo(float level, float duration)
    {
        // Brak muzyki, gdy scenę uruchomiono bez przejścia przez menu
        if (instance == null || instance.source == null)
            return;

        if (instance.fading != null)
            instance.StopCoroutine(instance.fading);

        instance.fading = instance.StartCoroutine(instance.Fade(level * instance.baseVolume, duration));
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
        fading = null;
    }
}
