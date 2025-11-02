using UnityEngine;

public class UnvisibleWall : MonoBehaviour
{
    [SerializeField] private GameObject[] objectsToActivate;
    [SerializeField] private int disactivationCount;    
    private int disableCallsCount = 0;

    void OnEnable() => AllEvents.DeactivateUnvisibleWallEvent += Disable;

    void OnDisable() => AllEvents.DeactivateUnvisibleWallEvent -= Disable;

    private void Disable() 
    {
        if (++disableCallsCount == disactivationCount) Deactivate(); 
    }

    public void Deactivate()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
        for (int i = 0; i < objectsToActivate.Length; i++)
            objectsToActivate[i].SetActive(true);
        Destroy(gameObject);
    }
}