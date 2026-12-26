using UnityEngine;
using UnityEngine.EventSystems;

// Świeczka jest narysowana na tle chatki, a ten obiekt to przezroczyste pole na kartę zapałek
public class Candle : MonoBehaviour, IDropHandler
{
    [SerializeField] private ChatkaManager chatkaManager;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null)
            return;

        Card card = eventData.pointerDrag.GetComponent<Card>();

        if (card == null)
            return;

        if (card.cardName != "Card_Matches")
        {
            Debug.Log("Ta karta nie może zapalić świeczki!");
            return;
        }

        if (chatkaManager == null)
        {
            Debug.LogWarning("Nie przypisano ChatkaManager do Candle!");
            return;
        }

        // Rano świeczka nie jest już potrzebna
        if (GameState.CandleLit || GameState.HasSlept)
            return;

        GameState.LightCandle();
        chatkaManager.UpdateBackground();
        card.MarkAsUsed();

        Debug.Log("Zapałki zostały zużyte. Świeczka została zapalona!");
    }
}
