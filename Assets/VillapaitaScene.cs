using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VillapaitaScene : MonoBehaviour
{
    [SerializeField]
    private GameObject villapaita, nextScreen;
    [SerializeField]
    private Transform startPos, endPos;
    [SerializeField]
    private GameManager gameManager;

    private void OnEnable()
    {
        StartCoroutine(AnimateVillapaita());
    }

    private IEnumerator AnimateVillapaita()
    {
        var t = 0f;
        var duration = 1f;
        var start = startPos.position;
        var target = endPos.position;

        while (t < 1)
        {
            t += Time.deltaTime / duration;
            if (t > 1) t = 1;
            villapaita.transform.position = Vector2.Lerp(start, target, t);
            yield return null;
        }

        yield return new WaitForSeconds(1);
        gameManager.OpenScreen(nextScreen);
    }
}
