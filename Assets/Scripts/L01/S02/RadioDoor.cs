using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class RadioDoor : MonoBehaviour, IPointerClickHandler
{
    [Header("Audio")]
    [SerializeField] private AudioSource radioAudio;

    [Header("Radio Room")]
    [SerializeField] private RadioRoom radioRoom;

    private bool isPlaying = false;

    private void Start()
    {
        // Przywraca kartę radia po powrocie z mapy
        radioRoom.UpdateRoom();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Nie pozwalamy klikać podczas odtwarzania dźwięku
        if (isPlaying)
            return;

        // Pierwsze kliknięcie: dźwięk radia, następne: wejście do pokoju
        if (GameState.RadioHeard)
            radioRoom.Open();
        else
            StartCoroutine(PlayRadio());
    }

    private IEnumerator PlayRadio()
    {
        isPlaying = true;
        GameState.HearRadio();

        Debug.Log("Słychać radio zza drzwi...");

        radioAudio.Play();

        yield return new WaitForSeconds(3f);

        radioAudio.Stop();
        isPlaying = false;

        Debug.Log("Radio ucichło. Możesz ponownie kliknąć drzwi.");
    }
}
