using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class TriggerSFX : MonoBehaviour
{
    public AudioSource audioSourceSFX;
    public AudioClip audioClip;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("LightSwitch"))
        {
            audioSourceSFX.PlayOneShot(audioClip);
        }
    }
}
