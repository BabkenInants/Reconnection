using UnityEngine;

public class GunBox : MonoBehaviour
{
    [SerializeField] private bool isShotGun;
    [SerializeField] private int bullets;
    private bool check = false; //used for not destorying every instance on the scene
    private UIManager _UIManager;

    private void Start() => _UIManager = UIManager.Instance;

    private void Update()
    {
        if (!check) return;
        if (Input.GetKeyDown(KeyCode.F))
        {
            PlayerGun.Instance.LootGun(isShotGun);
            if (isShotGun) PlayerGun.Instance.GetShotGunBullets(bullets);
            else PlayerGun.Instance.GetMp5Bullets(bullets);
            _UIManager.gunBox_hintText.SetActive(false);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other) => ShowHint(other, true);

    private void OnTriggerExit2D(Collider2D other) => ShowHint(other, false);

    private void ShowHint(Collider2D other, bool show)
    {
        if (other.GetComponent<PlayerController>())
        {
            check = show;
            _UIManager.gunBox_hintText.SetActive(show);
        }
    }
}