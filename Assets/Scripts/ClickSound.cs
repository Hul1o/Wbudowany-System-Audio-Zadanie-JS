using UnityEngine;

public class ClickSound : MonoBehaviour
{
    private AudioSource source;

    void Start()
    {
        // Pobieramy komponent AudioSource z tego samego obiektu
        source = GetComponent<AudioSource>();
    }

    // Ta funkcja wykonuje siê automatycznie, gdy klikniesz obiekt z Colliderem
    void OnMouseDown()
    {
        if (source != null)
        {
            source.Play();
            Debug.Log("Klikniêto kwadrat - odtwarzam dŸwiêk!");
        }
    }
}