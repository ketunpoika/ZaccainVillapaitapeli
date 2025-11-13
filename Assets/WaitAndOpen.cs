using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitAndOpen : MonoBehaviour
{
    [SerializeField]
    private GameObject nextScreen;
    [SerializeField]
    private GameManager gameManager;
    [SerializeField]
    private float secondsToWait;

    private void OnEnable()
    {
        StartCoroutine(WaitForSecondsAndOpenScreen());
    }

    private IEnumerator WaitForSecondsAndOpenScreen()
    {
        yield return new WaitForSeconds(secondsToWait);
        yield return null;
        gameManager.OpenScreen(nextScreen);
    }
}
