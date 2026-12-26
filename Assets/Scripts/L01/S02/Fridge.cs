
using UnityEngine;
using UnityEngine.EventSystems;

public class Fridge : MonoBehaviour, IPointerClickHandler
{
    [Header("Food Card")]
    [SerializeField] private GameObject foodCard;

    private bool foodCollected = false;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (foodCollected)
            return;

        if (foodCard == null)
        {
            Debug.LogWarning("Nie przypisano karty Card_Food do lodówki!");
            return;
        }

        foodCollected = true;
        foodCard.SetActive(true);
        CardNotification.ShowCard("Konserwa");

        Debug.Log("Znaleziono konserwę w lodówce!");
    }
}
