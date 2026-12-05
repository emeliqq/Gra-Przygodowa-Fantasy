
using UnityEngine;
using UnityEngine.EventSystems;

public class RadioDoor : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private AudioSource radioAudio;

    private int clickCount = 0;

    public void OnPointerClick(PointerEventData eventData)
    {
        clickCount++;

        if (clickCount == 1)
        {
            radioAudio.Play();
            Debug.Log("Słychać radio zza drzwi...");
        }
        else if (clickCount == 2)
        {
            Debug.Log("Wchodzisz do pokoju z radiem / odbierasz radio!");
        }
    }
}
