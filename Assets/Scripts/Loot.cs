using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Loot : MonoBehaviour
{
    public items[] loots;
    public bool isLooted;
    
    public enum items
    {
        ShotGunBullets, MP5Bullets
    }
}
