using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VillapaitaShake : MonoBehaviour
{
    [SerializeField]
    private GameObject kuva;
    [SerializeField]
    private Transform startPos, midPos, endPos;

    private void OnEnable()
    {
        StartCoroutine(AnimateKuva());
    }

    private IEnumerator AnimateKuva()
    {
        var t = 0f;
        var duration = 1.5f;
        var start = startPos.position;
        var mid = midPos.position;
        var target = endPos.position;

        while (t < 1)
        {
            t += Time.deltaTime / duration;
            if (t > 1) t = 1;

            kuva.transform.position = start;
            yield return new WaitForSeconds(0.1f);
            kuva.transform.position = mid;
            yield return new WaitForSeconds(0.1f);
            kuva.transform.position = target;
            yield return new WaitForSeconds(0.1f);
        }
    }
}
