using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    [Header("Lock.cs")]
    public GameObject lock_lockImage;
    public Button[] lock_nextButtons;
    public Button[] lock_previousButtons;
    public Text[] lock_fields;
    [Header("Loot.cs")]
    public GameObject loot_mp5Image;
    public GameObject loot_shotgunImage;
    public Text loot_mp5Text;
    public Text loot_shotgunText;
    public GameObject loot_hintText;
    [Header("Note.cs")]
    public GameObject note_hintGO;
    public Text note_hintText;
    [Header("PlayerGun.cs")]
    public GameObject playerGun_bulletsUI;
    public Text playerGun_bulletsInMagazineText;
    public Text playerGun_bulletsLeftText;
    [Header("GunBox.cs")]
    public GameObject gunBox_hintText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
}
