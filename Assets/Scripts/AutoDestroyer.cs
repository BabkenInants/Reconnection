using System.Collections;
using UnityEngine;

public class AutoDestroyer : MonoBehaviour
{
    public float lifeTime;

    private void Start()
    {
        StartCoroutine(Destroy());
    }

    IEnumerator Destroy()
    {
        yield return new WaitForSeconds(lifeTime);
        Destroy(gameObject);
    }
}
