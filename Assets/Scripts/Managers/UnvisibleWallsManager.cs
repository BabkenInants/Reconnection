using UnityEngine;

public class UnvisibleWallsManager : MonoBehaviour, ISaveable
{
    public static UnvisibleWallsManager Instance;
    [SerializeField] private UnvisibleWall secondFloor;
    [SerializeField] private UnvisibleWall firstFloor;
    [SerializeField] private UnvisibleWall undergroundFloor;
    private int currentFloor;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ActivateFloor(int floor)
    {
        currentFloor = floor;
        if (floor == 2) secondFloor.enabled = true;
        else if (floor == 1) firstFloor.enabled = true;
        else if (floor == -1) undergroundFloor.enabled = true;
    }

    public void LoadData(SaveData save)
    {
        currentFloor = save.currentFloor;
        ActivateFloor(currentFloor);
    }

    public void SaveData(SaveData save) { } 
}
