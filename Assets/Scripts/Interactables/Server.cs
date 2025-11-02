using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Server : MonoBehaviour
{
    public bool riddleIsSolved { get; private set; }
    [SerializeField] private ServerBlock[] serverBlocks;
    [Header("Big Server")]
    [SerializeField] private bool isBigServer;
    [SerializeField] private Server SecondServer;
    [SerializeField] private GameObject LockedDoor;
    [SerializeField] private GameObject UnlockedDoor;
    [Header("Riddles")]
    [SerializeField] private bool isElectricityRiddle;
    [SerializeField] private GameObject[] images;
    [SerializeField] private GameObject riddlePanel;
    [SerializeField] private GameObject notWorkingLight;
    [SerializeField] private GameObject WorkingLight;
    [Header("SFX")]
    [SerializeField] private AudioClip successSound;
    [SerializeField] private AudioClip serverSounds;
    private int currentImageIndex;
    private PlayerController pc;
    private PlayerGun pg;
    private bool checkEsc;

    private void Start()
    {
        currentImageIndex = 0;
        images[0].GetComponent<Image>().color = new Color(173f / 255f, 173f / 255f, 173f / 255f, 1f);
        pc = PlayerController.Instance;
        pg = PlayerGun.Instance;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<PlayerController>() || riddleIsSolved) return;
        EnableOrDisableRiddle(true);
    }

    private void Update()
    {
        if (!checkEsc) return;
        if (Input.GetKeyDown(KeyCode.Escape))
            EnableOrDisableRiddle(false);
    }

    private void CheckIfIsSolved()
    {
        bool isSolved = true;
        for (int i = 0; i < 4; i++)
            if (Mathf.Round(images[i].GetComponent<RectTransform>().rotation.z) != 0)
                isSolved = false;
        if (isSolved)
        {
            if (isElectricityRiddle)
            {
                notWorkingLight.SetActive(false);
                WorkingLight.SetActive(true);
            }
            AudioManager.Instance.PlaySFX(successSound);
            riddleIsSolved = true;
            images[currentImageIndex].GetComponent<Image>().color = Color.white;
            StartCoroutine(DisableRoutine());
            if ((isBigServer && SecondServer.riddleIsSolved) || !isBigServer)
            {
                for (int i = 0; i < serverBlocks.Length; i++)
                    serverBlocks[i].enabled = true;
                AudioManager.Instance.PlayMusic(serverSounds);
                if (isBigServer)
                {
                    UnlockedDoor.SetActive(true);
                    LockedDoor.SetActive(false);
                }
                checkEsc = false;
            }
        }
    }

    private void EnableOrDisableRiddle(bool enable)
    {
        pc.canMove = !enable;
        pg.canShoot = !enable;
        riddlePanel.SetActive(enable);
        checkEsc = enable;
    }

    public void SelectImg(int index)
    {
        images[currentImageIndex].GetComponent<Image>().color = Color.white;
        currentImageIndex = index;
        images[currentImageIndex].GetComponent<Image>().color = new Color(173f / 255f, 173f / 255f, 173f / 255f, 1f);
    }

    public void RotateImg()
    {
        if (riddleIsSolved) return;
        Vector3 compassRotation = images[currentImageIndex].transform.eulerAngles;
        compassRotation.z += 90;
        images[currentImageIndex].transform.eulerAngles = compassRotation;
        CheckIfIsSolved();
    }

    IEnumerator DisableRoutine()
    {
        yield return new WaitForSeconds(.7f);
        EnableOrDisableRiddle(false);
        enabled = false;
    }
}