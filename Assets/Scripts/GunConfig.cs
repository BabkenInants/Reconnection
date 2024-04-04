using UnityEngine;

[CreateAssetMenu(fileName = "Unknown Gun", menuName = "GunConfig", order = 1)]
public class GunConfig : ScriptableObject
{
    public string Title;
    public GunType type;
    public int magazineSize;
    public float shootOffset;
    public int damageFromOneShot;
    public float force;
    
    public enum GunType
    {
        none, Riffle, ShotGun,
    }
}
