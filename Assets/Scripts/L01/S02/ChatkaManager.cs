
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ChatkaManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject exitConfirmationPanel;
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private GameObject safeExitPanel;
    [SerializeField] private GameObject sleepConfirmationPanel;

    [Header("Window")]
    [SerializeField] private GameObject windowNight;
    [SerializeField] private GameObject windowDay;

    [Header("Fade")]
    [SerializeField] private Image fadePanel;
    [SerializeField] private float fadeDuration = 4f;
    [SerializeField] private float blackScreenDuration = 4f;

    private bool hasSlept = false;
    private bool isSleeping = false;

    private void Start()
    {
        if (windowNight != null)
            windowNight.SetActive(true);

        if (windowDay != null)
            windowDay.SetActive(false);

        if (sleepConfirmationPanel != null)
            sleepConfirmationPanel.SetActive(false);

        if (fadePanel != null)
        {
            Color color = fadePanel.color;
            color.a = 0f;
            fadePanel.color = color;
            fadePanel.gameObject.SetActive(true);
        }
    }

    // Otwiera okno z pytaniem o sen
    public void ShowSleepConfirmation()
    {
        if (hasSlept || isSleeping)
            return;

        sleepConfirmationPanel.SetActive(true);
    }

    // Anuluje sen
    public void CancelSleep()
    {
        if (sleepConfirmationPanel != null)
            sleepConfirmationPanel.SetActive(false);
    }

    // Potwierdza sen
    public void ConfirmSleep()
    {
        if (hasSlept || isSleeping)
            return;

        if (sleepConfirmationPanel != null)
            sleepConfirmationPanel.SetActive(false);

        StartCoroutine(SleepTransition());
    }

    private IEnumerator SleepTransition()
    {
        isSleeping = true;

        // Przyciemnienie ekranu
        yield return StartCoroutine(Fade(0f, 1f));

        // Krótka chwila całkowitej czerni
        yield return new WaitForSeconds(blackScreenDuration);

        // Zmiana pory dnia
        if (windowNight != null)
            windowNight.SetActive(false);

        if (windowDay != null)
            windowDay.SetActive(true);

        hasSlept = true;

        // Rozjaśnienie ekranu
        yield return StartCoroutine(Fade(1f, 0f));

        isSleeping = false;

        Debug.Log("Bohaterka przespała noc. Nastał dzień.");
    }

    private IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        if (fadePanel == null)
        {
            Debug.LogWarning("Nie przypisano FadePanel w ChatkaManager!");
            yield break;
        }

        float elapsedTime = 0f;

        Color color = fadePanel.color;
        color.a = startAlpha;
        fadePanel.color = color;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsedTime / fadeDuration);
            color.a = Mathf.Lerp(startAlpha, targetAlpha, progress);
            fadePanel.color = color;

            yield return null;
        }

        color.a = targetAlpha;
        fadePanel.color = color;
    }

    // Otwiera okno potwierdzenia wyjścia
    public void ShowExitConfirmation()
    {
        if (isSleeping)
            return;

        exitConfirmationPanel.SetActive(true);
    }

    // Anuluje wyjście
    public void CancelExit()
    {
        exitConfirmationPanel.SetActive(false);
    }

    // Potwierdza wyjście
    public void ConfirmExit()
    {
        exitConfirmationPanel.SetActive(false);

        if (hasSlept)
        {
            safeExitPanel.SetActive(true);
        }
        else
        {
            deathPanel.SetActive(true);
        }
    }
}
