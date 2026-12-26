using UnityEngine;
using UnityEngine.UI;

// Pokazuje, że radio gra: świeci skala, rozchodzą się fale, a przy muzyce lecą nutki
public class RadioEffect : MonoBehaviour
{
    [SerializeField] private RadioBroadcast broadcast;

    [Header("Images")]
    [SerializeField] private Image glow;
    [SerializeField] private Image[] waves;
    [SerializeField] private Image[] notes;

    [Header("Animation")]
    [SerializeField] private float waveDuration = 1.8f;
    [SerializeField] private float noteDuration = 2.6f;
    [SerializeField] private float noteHeight = 75f;

    private Vector2[] noteStarts;
    private float notesVisibility;

    private void Awake()
    {
        noteStarts = new Vector2[notes.Length];

        for (int i = 0; i < notes.Length; i++)
            noteStarts[i] = notes[i].rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        notesVisibility = 0f;
        Animate();
    }

    private void Update()
    {
        Animate();
    }

    private void Animate()
    {
        // Po zabraniu radia muzyka gra dalej, ale na stole nie ma już czego animować
        bool playing = broadcast.IsPlaying && !GameState.RadioCollected;

        // Nutki znikają płynnie, gdy muzyka ustępuje lektorowi
        notesVisibility = Mathf.MoveTowards(notesVisibility, broadcast.IsMusicPlaying ? 1f : 0f, Time.deltaTime);

        SetAlpha(glow, playing ? 0.75f + 0.2f * Mathf.Sin(Time.time * 6f) : 0f);

        for (int i = 0; i < waves.Length; i++)
        {
            float progress = Mathf.Repeat(Time.time / waveDuration + (float)i / waves.Length, 1f);

            waves[i].rectTransform.localScale = Vector3.one * (0.85f + 0.75f * progress);
            SetAlpha(waves[i], playing ? 0.8f * Mathf.Sin(progress * Mathf.PI) : 0f);
        }

        for (int i = 0; i < notes.Length; i++)
        {
            float progress = Mathf.Repeat(Time.time / noteDuration + (float)i / notes.Length, 1f);
            float sway = 8f * Mathf.Sin(progress * 2f * Mathf.PI);

            notes[i].rectTransform.anchoredPosition = noteStarts[i] + new Vector2(sway, noteHeight * progress);
            notes[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, sway);
            SetAlpha(notes[i], playing ? notesVisibility * Mathf.Sin(progress * Mathf.PI) : 0f);
        }
    }

    private static void SetAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }
}
