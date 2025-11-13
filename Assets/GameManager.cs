using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject currentScreen;
    AudioSource m_AudioSource => GetComponent<AudioSource>();

    public void OpenScreen(GameObject screen)
    {
        currentScreen.SetActive(false);
        screen.SetActive(true);
        currentScreen = screen;
    }

    public void PlayAudioOneshot(AudioClip _audio)
    {
        m_AudioSource.Stop();
        m_AudioSource.PlayOneShot(_audio);
    }
}
