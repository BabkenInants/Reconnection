using System.Collections;
using UnityEngine;

public class teleport : MonoBehaviour
{
    public GameObject tpObject;
    public Vector3 tpPosition;
    public Animator transitionAnim;
    public float animDuration;
    private bool started;
    public bool isInServerRoom;
    public Server server;
    public bool resetLoot;
    public UnvisibleWall unvisibleWall;
    public Saves.AllSaves save;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() && !started)
        {
            if (!isInServerRoom || isInServerRoom && server.riddlesSolved)
            {
                StartCoroutine(Teleport());
                started = true;
            }
            Saves.Save(save);
        }
    }

    IEnumerator Teleport()
    {
        transitionAnim.SetTrigger("Close");
        tpObject.GetComponent<PlayerController>().canWalk = false;
        yield return new WaitForSeconds(animDuration);
        tpObject.transform.position = tpPosition;
        transitionAnim.SetTrigger("Open");
        tpObject.GetComponent<PlayerController>().canWalk = true;
        if (resetLoot)
        {
            tpObject.GetComponent<PlayerGun>().killedAllZombies = false;
            unvisibleWall.gameObject.SetActive(true);
            FindObjectOfType<PlayerController>().firstLootCollected = false;
        }
    }
}
