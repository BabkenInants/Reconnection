using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnvisibleWall : MonoBehaviour
{
    private PlayerGun pg;
    private bool deactivated;
    public GunConfig.GunType type;
    public GameObject[] activate;
    private bool firstLootCollected;

    private void Start()
    {
        pg = FindObjectOfType<PlayerGun>();
    }

    private void Update()
    {
        if (pg.hasShotGun && !deactivated && type == GunConfig.GunType.ShotGun &&
            pg.GetComponent<PlayerController>().firstLootCollected && !firstLootCollected||
            pg.hasMP5 && !deactivated && type == GunConfig.GunType.Riffle && 
            pg.GetComponent<PlayerController>().firstLootCollected && !firstLootCollected)
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            deactivated = true;
            pg.GetComponent<PlayerController>().canAttack = true;
            firstLootCollected = true;
            for (int i = 0; i < activate.Length; i++)
            {
                activate[i].SetActive(true);
            }
        }
    }
}
