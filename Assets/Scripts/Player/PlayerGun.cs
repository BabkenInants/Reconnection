using System.Collections;
using UnityEngine;

public class PlayerGun : MonoBehaviour, ISaveable
{
    public static PlayerGun Instance;
    public Gun currentGun { get; private set; }
    [HideInInspector] public bool canShoot = true;
    [HideInInspector] public int dir = 1;
    [SerializeField] private Gun ShotGun;
    [SerializeField] private Gun MP5;
    private IEnumerator shootingCoroutine;
    private bool hasGun;
    private int shotGunBullets;
    private int mp5Bullets;
    private bool reloading;
    private bool hasShotGun;
    private bool hasMP5;
    private UIManager _UIManager;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start() 
    {
        _UIManager = UIManager.Instance;
        Saves.Instance.LoadGame();
    }

    private void Update()
    {
        if (!canShoot || !hasGun) return;

        if (hasShotGun && Input.GetKeyDown("1")) SetGun(true);
        else if (hasMP5 && Input.GetKeyDown("2")) SetGun(false);

        if (!reloading && Input.GetKeyDown(KeyCode.R) && currentGun.magazineSize > currentGun.bullets)
        {
            int required = currentGun.magazineSize - currentGun.bullets;
            if (required > 0 && currentGun == MP5? mp5Bullets > 0 : shotGunBullets > 0)
            {
                reloading = true;
                int total = currentGun == MP5 ? mp5Bullets : shotGunBullets;
                if (total > required) total = required;
                currentGun.bullets += total;
                if (currentGun == MP5) mp5Bullets -= total;
                else shotGunBullets -= total;
                StartCoroutine(Reloading());
            }
        }
    }

    private IEnumerator ShootingRoutine()
    {
        while (true)
        {
            yield return null;
            if (!canShoot || !hasGun || reloading) continue;
            if ((Input.GetKeyDown(KeyCode.Mouse0) && currentGun == ShotGun) || (Input.GetKey(KeyCode.Mouse0) && currentGun == MP5))
            {
                if (currentGun.bullets == 0)
                {
                    AudioManager.Instance.PlaySFX(currentGun.endSound);
                    yield return new WaitForSeconds(currentGun.cooldown);
                    continue;
                }
                RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * dir, currentGun.distance, 1 << 3);
                if (hit.collider && hit.collider.GetComponent<ZombieAI>())
                    hit.collider.GetComponent<ZombieAI>().GetDamage(currentGun.damage);
                currentGun.anim.SetTrigger("Shoot");
                currentGun.flare.SetTrigger(currentGun == MP5 ? "MP5" : "ShotGun");
                AudioManager.Instance.PlaySFX(currentGun.shootSound);
                currentGun.bullets--;
                yield return new WaitForSeconds(currentGun.cooldown);
                UpdateBulletsUI();
            }
        }
    }

    private void UpdateBulletsUI()
    {
        if (!hasGun) return;
        if (!_UIManager.playerGun_bulletsUI.activeSelf) _UIManager.playerGun_bulletsUI.SetActive(true);
        _UIManager.playerGun_bulletsLeftText.text = (currentGun == MP5 ? mp5Bullets : shotGunBullets).ToString();
        _UIManager.playerGun_bulletsInMagazineText.text = currentGun.bullets + "/";
    }

    private IEnumerator Reloading()
    {
        AudioManager.Instance.PlaySFX(currentGun.rechargeSound);
        yield return new WaitForSeconds(currentGun == ShotGun ? .9f : .65f);
        UpdateBulletsUI();
        reloading = false;
    }

    public void SetGun(bool isShotGun)
    {
        if (shootingCoroutine == null)
        {
            shootingCoroutine = ShootingRoutine();
            StartCoroutine(shootingCoroutine);
        }
        ShotGun.gameObject.SetActive(isShotGun);
        MP5.gameObject.SetActive(!isShotGun);
        hasGun = true;
        if (isShotGun) hasShotGun = true;
        else hasMP5 = true;
        currentGun = isShotGun ? ShotGun : MP5;
        GetComponent<Animator>().SetBool("HasWeapon", true);
        UpdateBulletsUI();
    }

    public void LootGun(bool isShotGun)
    {
        SetGun(isShotGun);
        AllEvents.RaiseDeactivateUnvisibleWall();
    }

    public void GetShotGunBullets(int amount)
    {
        shotGunBullets += amount;
        UpdateBulletsUI();
    }

    public void GetMp5Bullets(int amount)
    {
        mp5Bullets += amount;
        UpdateBulletsUI();
    }

    public void SaveData(SaveData save)
    {
        if (hasGun)
        {
            save.bulletsInsideShotGun = ShotGun.bullets;
            save.bulletsInsideMP5 = MP5.bullets;
            save.currentGunIsShotGun = currentGun == ShotGun;
        }
        save.hasMP5 = hasMP5;
        save.hasShotGun = hasShotGun;
        save.shotGunBullets = shotGunBullets;
        save.mp5Bullets = mp5Bullets;
    }

    public void LoadData(SaveData save)
    {
        if (save.hasMP5) SetGun(false);
        if (save.hasShotGun) SetGun(true);
        if (hasGun) SetGun(save.currentGunIsShotGun);
        MP5.bullets = save.bulletsInsideMP5;
        ShotGun.bullets = save.bulletsInsideShotGun;
        shotGunBullets = save.shotGunBullets;
        mp5Bullets = save.mp5Bullets;
        UpdateBulletsUI();
    }
}