using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerGun : MonoBehaviour
{
    public Gun currentGun;
    public Gun ShotGun;
    public Gun MP5;
    public int dir = 1;
    public Text CurrentBullets;
    public Text MagazineSize;
    public bool hasGun;
    public bool canShoot = true;
    public bool killedAllZombies;
    public int zombiesKilled;
    
    private bool tryingToShoot;
    private bool endShooting;
    private bool lastStatus;
    public bool hasShotGun;
    public bool hasMP5;
    //Inventory
    public int shotGunBullets;
    public int mp5Bullets;
    private bool recharging;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && currentGun.Config.type == GunConfig.GunType.ShotGun && canShoot || 
            Input.GetKey(KeyCode.Mouse0) && currentGun.Config.type == GunConfig.GunType.Riffle && canShoot)
        {
            tryingToShoot = true;
        }

        if (Input.GetKeyUp(KeyCode.Mouse0) && currentGun.Config.type == GunConfig.GunType.Riffle)
        {
            tryingToShoot = false;
        }

        if (hasGun != lastStatus)
        {
            GetComponent<Animator>().SetBool("HasWeapon", hasGun);
            lastStatus = hasGun;
            if (hasGun)
            {
                StartCoroutine(EnableShoot()); 
                currentGun = FindObjectOfType<Gun>();
                endShooting = false;
                CurrentBullets.gameObject.SetActive(true);
                if (currentGun == ShotGun)
                {
                    MagazineSize.text = shotGunBullets.ToString();
                }
                else if (currentGun == MP5)
                {
                    MagazineSize.text = mp5Bullets.ToString();
                }
                CurrentBullets.text = currentGun.bullets + "/";
            }
            else
            {
                tryingToShoot = false;
                currentGun = null;
                endShooting = true;
                CurrentBullets.gameObject.SetActive(false);
            }
        }

        if (hasShotGun && hasMP5)
        {
            if (Input.GetAxisRaw("Mouse ScrollWheel") > 0 || Input.GetAxisRaw("Mouse ScrollWheel") < 0)
            {
                if (currentGun == MP5)
                    SetGun(ShotGun.Config.type, ShotGun.bullets);
                else if (currentGun == ShotGun)
                    SetGun(MP5.Config.type, MP5.bullets);
            }
        }

        if (Input.GetKeyDown(KeyCode.R) && currentGun.Config.magazineSize > currentGun.bullets)
        {
            int temp;
            if (currentGun == ShotGun && shotGunBullets > 0)
            {
                temp = currentGun.Config.magazineSize - currentGun.bullets;
                if (shotGunBullets >= temp)
                {
                    currentGun.bullets += temp;
                    shotGunBullets -= temp;
                }else if (shotGunBullets < temp)
                {
                    currentGun.bullets += shotGunBullets;
                    shotGunBullets = 0;
                }
                MagazineSize.text = shotGunBullets.ToString();
                Instantiate(currentGun.rechargeSound, transform);
                StartCoroutine(Recharging());
            }
            else if(currentGun == MP5 && mp5Bullets > 0)
            {
                temp = currentGun.Config.magazineSize - currentGun.bullets;
                if (mp5Bullets >= temp)
                {
                    currentGun.bullets += temp;
                    mp5Bullets -= temp;
                }else if (mp5Bullets < temp)
                {
                    currentGun.bullets += mp5Bullets;
                    mp5Bullets = 0;
                }
                MagazineSize.text = mp5Bullets.ToString();
                Instantiate(currentGun.rechargeSound, transform);
                StartCoroutine(Recharging());
            }
            CurrentBullets.text = currentGun.bullets + "/";
        }

        if (zombiesKilled >= 4)
        {
            killedAllZombies = true;
        }
    }

    IEnumerator EnableShoot()
    {
        while (true)
        {
            if(endShooting)
                break;
            //Shoot on mouse button down
            if (hasGun && currentGun.bullets > 0 && !recharging)
            {
                if (currentGun.Config.type == GunConfig.GunType.ShotGun && tryingToShoot && canShoot)
                {
                    tryingToShoot = false;
                    Instantiate(currentGun.BulletPrefab, currentGun.BulletSpawnpoint.position, 
                        currentGun.transform.rotation);
                    currentGun.anim.SetTrigger("Shoot");
                    currentGun.flare.SetBool("ShotGun", false);
                    yield return new WaitForSeconds(.01f);
                    currentGun.flare.SetBool("ShotGun", true);
                    Instantiate(currentGun.shootSound, transform);
                    currentGun.bullets--;
                    CurrentBullets.text = currentGun.bullets + "/";
                }
                else if (currentGun.Config.type == GunConfig.GunType.Riffle && tryingToShoot && canShoot)
                {
                    Instantiate(currentGun.BulletPrefab, currentGun.BulletSpawnpoint.position, 
                        currentGun.transform.rotation);
                    currentGun.anim.SetTrigger("Shoot");
                    currentGun.flare.SetBool("MP5", false);
                    yield return new WaitForSeconds(.005f);
                    currentGun.flare.SetBool("MP5", true);
                    Instantiate(currentGun.shootSound, transform);
                    currentGun.bullets--;
                    if(currentGun.bullets == 0)
                        Instantiate(currentGun.endSound, transform);
                    CurrentBullets.text = currentGun.bullets + "/";
                }
            }
            else if (currentGun.bullets == 0)
            {
                tryingToShoot = false;
            }
            //checking if there is a shootOffset
            if(!currentGun || currentGun.Config.shootOffset <= 0)
                yield return new WaitForSeconds(.1f);
            else if (currentGun && currentGun.Config.shootOffset > 0)
                yield return new WaitForSeconds(currentGun.Config.shootOffset);
        }
    }

    public void SetGun(GunConfig.GunType gun, int bullets)
    {
        if (gun == GunConfig.GunType.ShotGun)
        {
            ShotGun.gameObject.SetActive(true);
            MP5.gameObject.SetActive(false);
            currentGun = ShotGun;
            hasShotGun = true;
            MagazineSize.text = shotGunBullets.ToString();
        }
        else if (gun == GunConfig.GunType.Riffle)
        {
            MP5.gameObject.SetActive(true);
            ShotGun.gameObject.SetActive(false);
            currentGun = MP5;
            hasMP5 = true;
            MagazineSize.text = mp5Bullets.ToString();
        }
        currentGun.bullets = bullets;
        hasGun = true;
        canShoot = true;
        tryingToShoot = false;
        StartCoroutine(EnableShoot()); 
        endShooting = false;
        CurrentBullets.gameObject.SetActive(true);
        CurrentBullets.text = currentGun.bullets + "/";
    }

    IEnumerator Recharging()
    {
        recharging = true;
        if(currentGun == ShotGun)
            yield return new WaitForSeconds(.9f);
        else if(currentGun == MP5)
            yield return new WaitForSeconds(.65f);
        recharging = false;
    }
}
