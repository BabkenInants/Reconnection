using UnityEngine;

public class Note : MonoBehaviour
{
    [SerializeField] private GameObject noteUI;
    private bool check = false;
    private const string read = "Press E To Read";
    private const string close = "Press E To Close";
    private UIManager _UIManager;

    private void Start() => _UIManager = UIManager.Instance;

    private void Update()
    {
        if (!check) return;
        if (Input.GetKeyDown(KeyCode.E))
        {
            PlayerController.Instance.canMove = noteUI.activeSelf;
            PlayerGun.Instance.canShoot = noteUI.activeSelf;
            noteUI.SetActive(!noteUI.activeSelf);
            _UIManager.note_hintText.text = noteUI.activeSelf ? close : read;
        }
    }

    private void OnTriggerEnter2D(Collider2D other) => ShowHint(other, true);

    private void OnTriggerExit2D(Collider2D other) => ShowHint(other, false);

    private void ShowHint(Collider2D other, bool show)
    {
        if (noteUI.activeSelf) return;
        if (other.GetComponent<PlayerController>())
        {
            check = show;
            _UIManager.note_hintGO.SetActive(show);
        }
    }
}