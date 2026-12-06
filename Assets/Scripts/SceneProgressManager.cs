using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneProgressManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName;

    [Header("Next Button")]
    [SerializeField] private Button nextButton;

    private void Start()
    {
        if (nextButton != null)
            nextButton.interactable = false;
    }

    private void Update()
    {
        CheckSceneProgress();
    }

    private void CheckSceneProgress()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "L01_S01" && nextButton != null)
        {
            nextButton.interactable =
                GameState.MapUsed && GameState.FilterUsed;
        }
    }

    public void LoadNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("Nie ustawiono nazwy następnej sceny!");
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}