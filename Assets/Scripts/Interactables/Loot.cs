using UnityEngine;
using System.Collections;

public class Loot : MonoBehaviour
{
    [SerializeField] private int shotGunMagazines;
    [SerializeField] private int mp5Magazines;
    private bool isLooted;
    private bool check = false;
    private UIManager _UIManager;

    private void Start() => _UIManager = UIManager.Instance;

    private void Update()
    {
        if (!check || isLooted) return;
        if (Input.GetKeyDown(KeyCode.F))
        {
            isLooted = true;
            _UIManager.loot_hintText.SetActive(false);
            int totalShotGun = 6 * shotGunMagazines;
            int totalMP5 = 30 * mp5Magazines;
            PlayerGun.Instance.GetShotGunBullets(totalShotGun);
            PlayerGun.Instance.GetMp5Bullets(totalMP5);
            _UIManager.loot_shotgunImage.SetActive(totalShotGun > 0);
            if (totalShotGun > 0) _UIManager.loot_shotgunText.text = totalShotGun.ToString();
            _UIManager.loot_mp5Image.SetActive(true);
            if (totalMP5 > 0) _UIManager.loot_mp5Text.text = totalMP5.ToString();
            AllEvents.RaiseDeactivateUnvisibleWall();
            StartCoroutine(disableLootImages());
        }
    }

    private IEnumerator disableLootImages()
    {
        yield return new WaitForSeconds(4f);
        _UIManager.loot_shotgunImage.SetActive(false);
        _UIManager.loot_mp5Image.SetActive(false);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other) => ShowHint(other, true);

    private void OnTriggerExit2D(Collider2D other) => ShowHint(other, false);

    private void ShowHint(Collider2D other, bool show)
    {
        if (isLooted) show = false;
        if (other.GetComponent<PlayerController>())
        {
            check = show;
            _UIManager.loot_hintText.SetActive(show);
        }
    }
}