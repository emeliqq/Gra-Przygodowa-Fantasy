
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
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

    [Header("Background")]
    [SerializeField] private Image sceneBackground;
    [SerializeField] private Sprite nightDarkSprite;
    [SerializeField] private Sprite nightCandleSprite;
    [SerializeField] private Sprite morningSprite;

    [Header("Radio")]
    [SerializeField] private RadioBroadcast radioBroadcast;

    [Header("Fade")]
    [SerializeField] private Image fadePanel;
    [SerializeField] private float fadeDuration = 1.3f;
    [SerializeField] private float blackScreenDuration = 1.2f;

    [Header("Death")]
    [SerializeField] private float deathMessageDuration = 5f;

    private bool isSleeping = false;
    private bool isDying = false;

    private void Start()
    {
        UpdateBackground();

        if (windowNight != null)
            windowNight.SetActive(!GameState.HasSlept);

        if (windowDay != null)
            windowDay.SetActive(GameState.HasSlept);

        if (sleepConfirmationPanel != null)
            sleepConfirmationPanel.SetActive(false);

        if (exitConfirmationPanel != null)
            exitConfirmationPanel.SetActive(false);

        if (deathPanel != null)
            deathPanel.SetActive(false);

        if (safeExitPanel != null)
            safeExitPanel.SetActive(false);

        if (fadePanel != null)
        {
            Color color = fadePanel.color;
            color.a = 0f;
            fadePanel.color = color;
            fadePanel.gameObject.SetActive(true);
        }
    }

    // Ustawia tło: ciemna noc, noc ze świeczką albo ranek
    public void UpdateBackground()
    {
        Sprite sprite = nightDarkSprite;

        if (GameState.HasSlept)
            sprite = morningSprite;
        else if (GameState.CandleLit)
            sprite = nightCandleSprite;

        if (sceneBackground == null || sprite == null)
        {
            Debug.LogWarning("Nie przypisano tła w ChatkaManager!");
            return;
        }

        sceneBackground.sprite = sprite;
    }

    // Otwiera okno z pytaniem o sen
    public void ShowSleepConfirmation()
    {
        if (!GameState.HasReturnedToCabin)
        {
            Debug.Log("Najpierw musisz wrócić z pokoju radiowego.");
            return;
        }

        if (GameState.HasSlept || isSleeping)
            return;

        if (sleepConfirmationPanel != null)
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
        if (!GameState.HasReturnedToCabin)
            return;

        if (GameState.HasSlept || isSleeping)
            return;

        if (sleepConfirmationPanel != null)
            sleepConfirmationPanel.SetActive(false);

        StartCoroutine(SleepTransition());
    }

    private IEnumerator SleepTransition()
    {
        isSleeping = true;

        if (radioBroadcast != null)
            radioBroadcast.Stop();

        yield return StartCoroutine(Fade(0f, 1f));

        yield return new WaitForSeconds(blackScreenDuration);

        if (windowNight != null)
            windowNight.SetActive(false);

        if (windowDay != null)
            windowDay.SetActive(true);

        GameState.Sleep();
        UpdateBackground();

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
        if (isSleeping || isDying)
            return;

        if (exitConfirmationPanel != null)
            exitConfirmationPanel.SetActive(true);
    }

    // Anuluje wyjście
    public void CancelExit()
    {
        if (exitConfirmationPanel != null)
            exitConfirmationPanel.SetActive(false);
    }

    // Potwierdza wyjście
    public void ConfirmExit()
    {
        if (isSleeping || isDying)
            return;

        if (exitConfirmationPanel != null)
            exitConfirmationPanel.SetActive(false);

        if (GameState.HasReturnedToCabin && GameState.HasSlept)
        {
            GameState.ExitCabin();

            if (safeExitPanel != null)
                safeExitPanel.SetActive(true);

            Debug.Log("Bohaterka bezpiecznie opuściła chatkę.");
        }
        else
        {
            StartCoroutine(DeathTransition());
        }
    }

    // Komunikat o śmierci i powrót do menu
    private IEnumerator DeathTransition()
    {
        isDying = true;

        if (deathPanel != null)
            deathPanel.SetActive(true);
        else
            Debug.LogWarning("Nie przypisano DeathPanel!");

        Debug.Log("Bohaterka nie wykonała wymaganych czynności i zginęła.");

        yield return new WaitForSeconds(deathMessageDuration);

        SceneManager.LoadScene("MainMenu");
    }
}
