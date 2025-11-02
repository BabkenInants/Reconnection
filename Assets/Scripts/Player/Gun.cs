using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Config")]
    public int magazineSize;
    public float cooldown;
    public int damage;
    public int distance;
    public int bullets;
    public Animator anim;
    public Animator flare;
    public AudioClip shootSound;
    public AudioClip endSound;
    public AudioClip rechargeSound;
    [SerializeField] private GameObject BulletCasePrefab;
    [SerializeField] private Transform BulletCaseSpawnPoint;

    //Is used in animation
    public void SpawnBulletCase() =>
        Instantiate(BulletCasePrefab, BulletCaseSpawnPoint.position, Quaternion.identity);
}