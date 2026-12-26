using UnityEngine;
using UnityEngine.UI;

// Pokój z radiem: panel wyświetlany nad chatką, otwierany drzwiami Radio_Door
public class RadioRoom : MonoBehaviour
{
    [Header("Background")]
    [SerializeField] private Image background;
    [SerializeField] private Sprite withRadioSprite;
    [SerializeField] private Sprite withoutRadioSprite;

    [Header("Radio")]
    [SerializeField] private GameObject radioOnTable;
    [SerializeField] private GameObject radioCard;

    [Header("Audio")]
    [SerializeField] private RadioBroadcast broadcast;

    // Wejście do pokoju
    public void Open()
    {
        UpdateRoom();
        gameObject.SetActive(true);
        broadcast.Play();
    }

    // Powrót do chatki
    public void Close()
    {
        GameState.ReturnToCabin();
        gameObject.SetActive(false);
    }

    // Kliknięcie radia na stole
    public void TakeRadio()
    {
        if (GameState.RadioCollected)
            return;

        // Radio można zabrać dopiero, gdy skończy mówić lektor
        if (!GameState.BroadcastFinished)
        {
            CardNotification.Show("Radio wciąż gra...");
            return;
        }

        GameState.CollectRadio();
        UpdateRoom();
        CardNotification.ShowCard("Radio");

        Debug.Log("Dodano radio do ekwipunku!");
    }

    // Ustawia tło, radio na stole i kartę zgodnie ze stanem gry
    public void UpdateRoom()
    {
        bool collected = GameState.RadioCollected;

        background.sprite = collected ? withoutRadioSprite : withRadioSprite;
        radioOnTable.SetActive(!collected);

        if (collected)
            radioCard.SetActive(true);
    }
}
