using UnityEngine;

public class SwitchScript : MonoBehaviour
{
    // Tutaj w Inspektorze przeci¹gniesz obiekt RedLight
    public GameObject redLight;

    // Opcjonalnie: dŸwiêk klikniêcia
    private AudioSource clickSound;

    void Start()
    {
        clickSound = GetComponent<AudioSource>();
    }

    void OnMouseDown()
    {
        if (redLight != null)
        {
            // Sprawdza czy œwiat³o jest aktywne i ustawia stan przeciwny
            bool currentState = redLight.activeSelf;
            redLight.SetActive(!currentState);

            // Odtwórz dŸwiêk jeœli jest przypisany
            if (clickSound != null)
            {
                clickSound.Play();
            }

            Debug.Log("Prze³¹czono œwiat³o! Obecny stan: " + !currentState);
        }
        else
        {
            Debug.LogError("Nie przypisa³eœ obiektu RedLight do skryptu!");
        }
    }
}