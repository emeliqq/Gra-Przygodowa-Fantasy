
using UnityEngine;
using UnityEngine.EventSystems;

public class Couch : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private ChatkaManager chatkaManager;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (chatkaManager != null)
        {
            chatkaManager.ShowSleepConfirmation();
        }
        else
        {
            Debug.LogWarning("Nie przypisano ChatkaManager do Couch!");
        }
    }
}
