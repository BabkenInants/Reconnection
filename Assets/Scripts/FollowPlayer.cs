using UnityEngine;

public class FollowPlayer : MonoBehaviour, ISaveable
{
    [SerializeField] private Transform targetTransform;
    [SerializeField] private float speed = 2;
    [SerializeField] private Vector2 offset;

    private void Start() => transform.position = targetTransform.position;
    private void OnEnable() => AllEvents.OnTeleport += ChangePos;
    private void OnDisable() => AllEvents.OnTeleport -= ChangePos;

    private void ChangePos(Vector3 position)
    {
        Vector3 pos = position;
        pos.z = -10;
        transform.position = pos + (Vector3)offset;
    }

    private void FixedUpdate()
    {
        Vector3 pos = targetTransform.position + (Vector3)offset;
        pos.z = -10;
        transform.position = Vector3.Lerp(transform.position, pos, Time.fixedDeltaTime * speed);
    }

    public void SaveData(SaveData save){}

    public void LoadData(SaveData save) => ChangePos(save.playerPosition);
}