
using UnityEngine;
using UnityEngine.EventSystems;

public class ExitDoor : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private ChatkaManager chatkaManager;

    public void OnPointerClick(PointerEventData eventData)
    {
        chatkaManager.ShowExitConfirmation();
    }
}
