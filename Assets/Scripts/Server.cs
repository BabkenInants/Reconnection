using System;
using System.Collections;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

public class Server : MonoBehaviour
{
    public ServerType serverType;
    [Header("Little Server")] 
    public RiddleType riddle;
    public AudioSource successSound;
    [Header("Big Server")] 
    public Server SecondServer;
    
    [Header("Images Riddle")] 
    public GameObject[] images;
    public RectTransform defaultImage;
    public GameObject riddlePanel;
    public bool riddlesSolved;
    public ServerBlock[] serverBlocks;
    public AudioSource serverSounds;
    private RectTransform currentImage;
    private PlayerController pc;
    private PlayerGun pg;
    private bool checkEsc;
    public GameObject notWorkingLight;
    public GameObject WorkingLight;
    private bool setCanMove = true;
    
    public enum RiddleType
    {
        Images, Electricity
    }

    public enum ServerType
    {
        little, big
    }

    private void Start()
    {
        currentImage = defaultImage;
        pc = FindObjectOfType<PlayerController>();
        pg = FindObjectOfType<PlayerGun>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other);
        if (other.GetComponent<PlayerController>() && !riddlesSolved)
        {
            pc.canMove = false;
            pg.canShoot = false;
            riddlePanel.SetActive(true);
            checkEsc = true;
        }
    }

    private void Update()
    {
        if (checkEsc)
        {
            if (Mathf.Round(images[0].GetComponent<RectTransform>().rotation.z) is 0 &&
                Mathf.Round(images[1].GetComponent<RectTransform>().rotation.z) is 0 &&
                Mathf.Round(images[2].GetComponent<RectTransform>().rotation.z) is 0 &&
                Mathf.Round(images[3].GetComponent<RectTransform>().rotation.z) is 0)
            {
                if (riddle == RiddleType.Electricity)
                {
                    notWorkingLight.SetActive(false);
                    WorkingLight.SetActive(true);
                }
                if (setCanMove)
                {
                    pc.canMove = true;
                    pg.canShoot = true;
                    setCanMove = false;
                }
                successSound.enabled = true;
                riddlesSolved = true;
                StartCoroutine(off());
                if (serverType == ServerType.little)
                {
                    for (int i = 0; i < serverBlocks.Length; i++)
                    {
                        serverBlocks[i].enabled = true;
                    }
                    checkEsc = false;
                    serverSounds.enabled = true;
                }
                else if (serverType == ServerType.big)
                {
                    if (SecondServer.riddlesSolved)
                    {
                        for (int i = 0; i < serverBlocks.Length; i++)
                        {
                            serverBlocks[i].enabled = true;
                        }
                        serverSounds.enabled = true;
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                pc.canMove = true;
                pg.canShoot = true;
                riddlePanel.SetActive(false);
                checkEsc = false;
                setCanMove = true;
            }
        }
    }

    public void SelectImg(RectTransform image)
    {
        currentImage = image;
    }

    public void RotateImg()
    {
        Vector3 compassRotation = currentImage.transform.eulerAngles;
        compassRotation.z += 90;
        currentImage.transform.eulerAngles = compassRotation;
    }

    IEnumerator off()
    {
        yield return new WaitForSeconds(.7f);
        riddlePanel.SetActive(false);
    }
}
