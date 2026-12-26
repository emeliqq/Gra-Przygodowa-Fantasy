using System.Collections;
using TMPro;
using UnityEngine;

// Krótki napis po otrzymaniu karty. Wygląd ustawia się w prefabie Assets/Resources/CardNotification
public class CardNotification : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Time")]
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float visibleDuration = 2f;

    private static CardNotification current;

    // Przykład: CardNotification.ShowCard("Radio");
    public static void ShowCard(string cardTitle)
    {
        Show("Otrzymujesz nową kartę\n<size=130%>" + cardTitle + "</size>");
    }

    public static void Show(string message)
    {
        CardNotification prefab = Resources.Load<CardNotification>("CardNotification");

        if (prefab == null)
        {
            Debug.LogWarning("Brak prefabu CardNotification w Assets/Resources!");
            return;
        }

        // Nowy napis zastępuje poprzedni
        if (current != null)
            Destroy(current.gameObject);

        current = Instantiate(prefab);
        current.messageText.text = message;
        current.StartCoroutine(current.Play());
    }

    private IEnumerator Play()
    {
        yield return Fade(0f, 1f);
        yield return new WaitForSeconds(visibleDuration);
        yield return Fade(1f, 0f);

        Destroy(gameObject);
    }

    private IEnumerator Fade(float from, float to)
    {
        for (float time = 0f; time < fadeDuration; time += Time.deltaTime)
        {
            canvasGroup.alpha = Mathf.Lerp(from, to, time / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = to;
    }
}
