
using UnityEngine;

public class ChatkaManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject exitConfirmationPanel;
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private GameObject safeExitPanel;

    [Header("Window")]
    [SerializeField] private GameObject windowNight;
    [SerializeField] private GameObject windowDay;

    private bool hasSlept = false;

    private void Start()
    {
        // Początkowo w chatce jest noc
        windowNight.SetActive(true);
        windowDay.SetActive(false);
    }

    public void Sleep()
    {
        if (hasSlept)
        {
            Debug.Log("Bohaterka już spała.");
            return;
        }

        hasSlept = true;

        // Zmiana nocy na dzień
        windowNight.SetActive(false);
        windowDay.SetActive(true);

        Debug.Log("Bohaterka przespała noc. Nastał dzień.");
    }

    public void ShowExitConfirmation()
    {
        exitConfirmationPanel.SetActive(true);
    }

    public void CancelExit()
    {
        exitConfirmationPanel.SetActive(false);
    }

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
