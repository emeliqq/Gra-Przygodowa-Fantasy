
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public string cardName = "Karta";

    [Header("Latarka")]
    [SerializeField] private Sprite chargedFlashlightSprite;
    [SerializeField] private Sprite unchargedFlashlightSprite;

    [Header("Dźwięki")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip placeSound;

    private Vector3 startPosition;
    private CanvasGroup canvasGroup;
    private Image cardImage;

    private bool wasUsed = false;
    private bool isCharged = false;

    public bool IsCharged => isCharged;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        cardImage = GetComponent<Image>();

        if (cardName == "Card_Map" && GameState.MapUsed)
        {
            gameObject.SetActive(false);
        }

        if (cardName == "Card_Matches" && GameState.CandleLit)
        {
            gameObject.SetActive(false);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (wasUsed) return;

        startPosition = transform.position;

        if (pickupSound != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, Camera.main.transform.position);
        }

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (wasUsed) return;

        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        if (wasUsed)
        {
            return;
        }

        transform.position = startPosition;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (cardName != "Card_Flashlight" || isCharged)
            return;

        if (eventData.pointerDrag == null)
            return;

        Card draggedCard = eventData.pointerDrag.GetComponent<Card>();

        if (draggedCard == null)
            return;

        if (draggedCard.cardName == "Card_Battery")
        {
            ChargeFlashlight(draggedCard);
        }
    }

    private void ChargeFlashlight(Card batteryCard)
    {
        if (chargedFlashlightSprite == null)
        {
            Debug.LogWarning("Nie przypisano grafiki naładowanej latarki!");
            return;
        }

        if (cardImage == null)
        {
            Debug.LogWarning("Nie znaleziono komponentu Image na karcie latarki!");
            return;
        }

        cardImage.sprite = chargedFlashlightSprite;

        isCharged = true;
        batteryCard.MarkAsUsed();

        Debug.Log("Latarka została naładowana baterią!");
    }

    public void UseFlashlight()
    {
        if (!isCharged)
            return;

        isCharged = false;

        if (unchargedFlashlightSprite != null && cardImage != null)
        {
            cardImage.sprite = unchargedFlashlightSprite;
        }

        PlayPlaceSound();

        Debug.Log("Latarka rozjaśniła pokój i została rozładowana!");
    }

    public void MarkAsUsed()
    {
        if (wasUsed) return;

        wasUsed = true;
        PlayPlaceSound();
        Destroy(gameObject);
    }

    private void PlayPlaceSound()
    {
        if (placeSound != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(placeSound, Camera.main.transform.position);
        }
    }
}
