using UnityEngine;
public class SaveData
{
    public Vector2 playerPosition;
    public int shotGunBullets = 0;
    public int mp5Bullets = 0;
    public int bulletsInsideShotGun = 6;
    public int bulletsInsideMP5 = 30;
    public bool currentGunIsShotGun;
    public bool hasShotGun = false;
    public bool hasMP5 = false;
    public Saves.Checkpoints checkpoint;
    public int currentFloor;
    public int playerHealth = 50;
}