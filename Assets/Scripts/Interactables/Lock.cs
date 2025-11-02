using UnityEngine;

public class Lock : MonoBehaviour
{
    [SerializeField] private GameObject unlockedDoor;
    [SerializeField] private char[] password = new char[4];
    [SerializeField] private char[] symbols;
    private int[] indexes = new int[4]{0, 0, 0, 0};
    private PlayerController playerController;
    private PlayerGun playerGun;
    private UIManager _UIManager;

    void Start() => _UIManager = UIManager.Instance;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<PlayerController>()) return;
        playerGun = other.GetComponent<PlayerGun>();
        playerController = other.GetComponent<PlayerController>();
        playerController.canMove = false;
        playerGun.canShoot = false;
        _UIManager.lock_lockImage.SetActive(true);
        for (int i = 0; i < 4; i++)
        {
            int index = i;
            _UIManager.lock_fields[i].text = symbols[indexes[i]].ToString();
            _UIManager.lock_nextButtons[i].onClick.RemoveAllListeners();
            _UIManager.lock_nextButtons[i].onClick.AddListener(() => { Next(index); });
            _UIManager.lock_previousButtons[i].onClick.RemoveAllListeners();
            _UIManager.lock_previousButtons[i].onClick.AddListener(() => { Previous(index); });
        }
    }

    private void Update()
    {
        if (_UIManager.lock_lockImage.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            _UIManager.lock_lockImage.SetActive(false);
            PlayerController.Instance.canMove = true;
            PlayerGun.Instance.canShoot = true;
        }
    }

    private void TryToUnlock()
    {
        bool unlock = true;
        for (int i = 0; i < 4; i++)
            if (password[i] != symbols[indexes[i]])
                unlock = false;
        if (!unlock) return;
        unlockedDoor.SetActive(true);
        _UIManager.lock_lockImage.SetActive(false);
        gameObject.SetActive(false);
        playerController.canMove = true;
        playerGun.canShoot = true;
    }

    public void Next(int id)
    {
        indexes[id] += indexes[id] == symbols.Length - 1 ? -indexes[id] : 1;
        _UIManager.lock_fields[id].text = symbols[indexes[id]].ToString();
        TryToUnlock();
    }

    public void Previous(int id)
    {
        indexes[id] += indexes[id] == 0? symbols.Length - 1 : -1;
        _UIManager.lock_fields[id].text = symbols[indexes[id]].ToString();
        TryToUnlock();
    }
}