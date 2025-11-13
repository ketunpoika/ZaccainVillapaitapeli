using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayAudioOnEnable : MonoBehaviour
{
    [SerializeField] AudioSource m_AudioSource;
    [SerializeField] AudioClip m_Clip;

    private void OnEnable()
    {
        m_AudioSource.Stop();
        m_AudioSource.PlayOneShot(m_Clip);
    }
}
