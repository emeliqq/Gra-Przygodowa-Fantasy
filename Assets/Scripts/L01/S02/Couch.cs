
using UnityEngine;
using UnityEngine.EventSystems;

public class Couch : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private ChatkaManager chatkaManager;

    public void OnPointerClick(PointerEventData eventData)
    {
        chatkaManager.Sleep();
    }
}
