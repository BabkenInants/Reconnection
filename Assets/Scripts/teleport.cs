using System.Collections;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    [SerializeField] private GameObject tpObject;
    [SerializeField] private Transform tpPosition;
    [SerializeField] private Animator transitionAnim;
    [SerializeField] private float animDuration;
    [SerializeField] private Server server;
    [SerializeField] private int floor;
    private bool started;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<PlayerController>() || started) return;
        if (!server || (server && server.riddleIsSolved))
        {
            Saves.current.playerPosition = tpPosition.position;
            Saves.current.currentFloor = floor;
            StartCoroutine(TeleportRoutine());
            started = true;
        }
        Saves.Instance.SaveGame(Saves.Checkpoints.Game);
    }

    IEnumerator TeleportRoutine()
    {
        transitionAnim.SetTrigger("Close");
        tpObject.GetComponent<PlayerController>().canMove = false;
        yield return new WaitForSeconds(animDuration);
        AllEvents.RaiseOnTeleport(tpPosition.position);
        tpObject.transform.position = tpPosition.position;
        transitionAnim.SetTrigger("Open");
        tpObject.GetComponent<PlayerController>().canMove = true;
        UnvisibleWallsManager.Instance.ActivateFloor(floor);
    }
}