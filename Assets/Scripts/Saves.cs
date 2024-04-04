using UnityEngine;
using UnityEngine.SceneManagement;

public class Saves : MonoBehaviour
{
    public static AllSaves CurrentSave;
    public static int CurrentSaveIndex;
    
    public enum AllSaves
    {
        CutSceneLose, SixthFloor, SecondFloor, FirstFloor, Underground, Finish, none
    }

    private void Start()
    {
        CurrentSaveIndex = PlayerPrefs.GetInt("SaveIndex");
        CurrentSave = IndexToSave(CurrentSaveIndex);
    }

    public static AllSaves IndexToSave(int index)
    {
        switch (index)
        {
            case 1: return AllSaves.CutSceneLose;
            case 2: return AllSaves.SixthFloor;
            case 3: return AllSaves.SecondFloor;
            case 4: return AllSaves.FirstFloor;
            case 5: return AllSaves.Underground;
            case 6: return AllSaves.Finish;
        }
        return 0;
    }
    
    public static int SaveToIndex(AllSaves save)
    {
        switch (save)
        {
            case AllSaves.CutSceneLose: return 1;
            case AllSaves.SixthFloor: return 2;
            case AllSaves.SecondFloor: return 3;
            case AllSaves.FirstFloor: return 4;
            case AllSaves.Underground: return 5;
            case AllSaves.Finish: return 6;
        }
        return 0;
    }

    public static void Load(AllSaves save)
    {
        CurrentSave = save;
        switch (save)
        {
            case AllSaves.CutSceneLose:
                SceneManager.LoadScene("Starting Cutscene"); break;
            case AllSaves.SixthFloor:
                SceneManager.LoadScene("Game");
                break;
            case AllSaves.SecondFloor: 
                PlayerPrefs.SetFloat("PlayerX", 68.77f);
                PlayerPrefs.SetFloat("PlayerY", -39.19f);
                SceneManager.LoadScene("Game");
                break;
            case AllSaves.FirstFloor: 
                SceneManager.LoadScene("Game");
                PlayerPrefs.SetFloat("PlayerX", 2.77f);
                PlayerPrefs.SetFloat("PlayerY", -66.442f);
                break;
            case AllSaves.Underground: 
                SceneManager.LoadScene("Game");
                PlayerPrefs.SetFloat("PlayerX", 68.852f);
                PlayerPrefs.SetFloat("PlayerY", -93.19f);
                break;
            case AllSaves.Finish:
                SceneManager.LoadScene("Ending");
                break;
        }
    }

    public static void Save(AllSaves save)
    {
        PlayerPrefs.SetInt("SaveIndex", SaveToIndex(save));

        if (save != AllSaves.CutSceneLose || save != AllSaves.Finish)
        {
            if (SaveToIndex(save) > 3)
            {
                PlayerPrefs.SetInt("ShotGunBulletsInv", FindObjectOfType<PlayerGun>().shotGunBullets);
                PlayerPrefs.SetInt("ShotGunBullets", FindObjectOfType<PlayerGun>().ShotGun.bullets);
                if(FindObjectOfType<PlayerGun>().currentGun == FindObjectOfType<PlayerGun>().ShotGun)
                    PlayerPrefs.SetString("CurrentGun", "ShotGun");
                PlayerPrefs.SetInt("HasShotGun", 1);
            }

            if (SaveToIndex(save) > 4)
            {
                PlayerPrefs.SetInt("MP5BulletsInv", FindObjectOfType<PlayerGun>().mp5Bullets);
                PlayerPrefs.SetInt("MP5Bullets", FindObjectOfType<PlayerGun>().MP5.bullets);
                if(FindObjectOfType<PlayerGun>().currentGun == FindObjectOfType<PlayerGun>().ShotGun)
                    PlayerPrefs.SetString("CurrentGun", "ShotGun");
                else if(FindObjectOfType<PlayerGun>().currentGun == FindObjectOfType<PlayerGun>().MP5)
                    PlayerPrefs.SetString("CurrentGun", "Mp5");
                PlayerPrefs.SetInt("HasMP5", 1);
            }

            if (SaveToIndex(save) >= 4)
            {
                PlayerPrefs.SetInt("StartZombs", 1);
            }
        }
    }
}
