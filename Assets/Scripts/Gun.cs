using UnityEngine;

public class Gun : MonoBehaviour
{
    public GunConfig Config;
    public GameObject BulletPrefab;
    public Transform BulletSpawnpoint;
    public GameObject BulletCasePrefab;
    public Transform BulletCaseSpawnPoint;
    public Animator anim;
    public Animator flare;
    public int bullets;
    public GameObject shootSound;
    public GameObject endSound;
    public GameObject rechargeSound;

    private void OnEnable()
    {
        FindObjectOfType<PlayerGun>().hasGun = true;
    }

    public void SpawnBulletCase()
    {
        Instantiate(BulletCasePrefab, BulletCaseSpawnPoint.position, Quaternion.identity);
    }
}