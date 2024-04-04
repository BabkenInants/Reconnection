using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ServerBlock : MonoBehaviour
{
    public SpriteRenderer ltIm;
    public SpriteRenderer rtIm;
    public SpriteRenderer ldIm;
    public SpriteRenderer rdIm;
    public Sprite[] lt;
    public Sprite[] rt;
    public Sprite[] ld;
    public Sprite[] rd;
    public float minTime;
    public float maxTime;

    private void OnEnable()
    {
        ltIm.gameObject.SetActive(true);
        rtIm.gameObject.SetActive(true);
        ldIm.gameObject.SetActive(true);
        rdIm.gameObject.SetActive(true);
        StartCoroutine(LeftTop());
        StartCoroutine(RightTop());
        StartCoroutine(LeftDown());
        StartCoroutine(RightDown());
    }

    IEnumerator LeftTop()
    {
        while (true)
        {
            ltIm.sprite = lt[Random.Range(0, lt.Length)];
            yield return new WaitForSeconds(Random.Range(minTime, maxTime));
        }
    }
    
    IEnumerator RightTop()
    {
        while (true)
        {
            rtIm.sprite = rt[Random.Range(0, rt.Length)];
            yield return new WaitForSeconds(Random.Range(minTime, maxTime));
        }
    }
    
    IEnumerator LeftDown()
    {
        while (true)
        {
            ldIm.sprite = ld[Random.Range(0, ld.Length)];
            yield return new WaitForSeconds(Random.Range(minTime, maxTime));
        }
    }
    
    IEnumerator RightDown()
    {
        while (true)
        {
            rdIm.sprite = rd[Random.Range(0, rd.Length)];
            yield return new WaitForSeconds(Random.Range(minTime, maxTime));
        }
    }
}
