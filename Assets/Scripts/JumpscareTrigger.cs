using UnityEngine;
using System.Collections; // Wymagane dla Coroutine

public class JumpscareTrigger : MonoBehaviour
{
    public GameObject jumpscareImage; // Przeci¹gnij tu JumpscareImage
    public AudioSource jumpscareAudio; // Przeci¹gnij tu JumpscareSound
    public float displayTime = 1.5f;   // Jak d³ugo ma trwaæ jumpscare

    private bool hasTriggered = false; // ¯eby jumpscare by³ tylko raz

    void OnMouseDown()
    {
        if (!hasTriggered)
        {
            StartCoroutine(ShowJumpscare());
        }
    }

    IEnumerator ShowJumpscare()
    {
        hasTriggered = true;

        // 1. Poka¿ obrazek i puœæ dŸwiêk
        if (jumpscareImage != null) jumpscareImage.SetActive(true);
        if (jumpscareAudio != null) jumpscareAudio.Play();

        // 2. Czekaj okreœlony czas
        yield return new WaitForSeconds(displayTime);

        // 3. Schowaj obrazek
        if (jumpscareImage != null) jumpscareImage.SetActive(false);
    }
}