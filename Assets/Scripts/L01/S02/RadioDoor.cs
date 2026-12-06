
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class RadioDoor : MonoBehaviour, IPointerClickHandler
{
    [Header("Audio")]
    [SerializeField] private AudioSource radioAudio;

    [Header("Radio Card")]
    [SerializeField] private GameObject radioCard;

    private int clickCount = 0;
    private bool radioCollected = false;
    private bool isPlaying = false;

    public void OnPointerClick(PointerEventData eventData)
    {
        // Nie pozwalamy klikać podczas odtwarzania dźwięku
        if (isPlaying || radioCollected)
            return;

        if (clickCount == 0)
        {
            clickCount++;
            StartCoroutine(PlayRadio());
        }
        else if (clickCount == 1)
        {
            clickCount++;
            CollectRadio();
        }
    }

    private IEnumerator PlayRadio()
    {
        isPlaying = true;

        Debug.Log("Słychać radio zza drzwi...");

        radioAudio.Play();

        yield return new WaitForSeconds(3f);

        radioAudio.Stop();
        isPlaying = false;

        Debug.Log("Radio ucichło. Możesz ponownie kliknąć drzwi.");
    }

    private void CollectRadio()
    {
        if (radioCollected)
            return;

        radioCollected = true;

        if (radioCard != null)
        {
            radioCard.SetActive(true);
            Debug.Log("Dodano radio do ekwipunku!");
        }
        else
        {
            Debug.LogWarning("Nie przypisano karty Radio!");
        }
    }
}
