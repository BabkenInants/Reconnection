using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class QTE : MonoBehaviour
{
    public KeyCode[] keyCodes = {KeyCode.Space, KeyCode.Q, KeyCode.E, KeyCode.F};
    public GameObject Hint;
    public Text kcText;
    public Image hintLoadImage;
    public float clickValue;
    public float playerKillTime;
    public float zombieKillTime;
    public float respawnTime;
    public GameObject LoseMenu;
    
    private float hintLoad;
    private KeyCode currentKeyCode = KeyCode.None;
    private PlayableDirector _playable;
    private bool started;
    private bool ended;
    private bool isPushing;
    private bool canPush;
    private bool wined;
    private bool waitForPush; //After Dieing waiting for space

    private void Start()
    {
        _playable = GetComponent<PlayableDirector>();
        Hint.SetActive(false);
        hintLoadImage.gameObject.SetActive(false);
        if (PlayerPrefs.GetInt("Died") == 1)
        {
            _playable.time = respawnTime;
        }
    }

    private void Update()
    {
        if (started && currentKeyCode != KeyCode.None)
        {
            if (Input.GetKey(currentKeyCode) && canPush)
            {
                isPushing = true;
                canPush = false;
            }

            if (Input.GetKeyUp(currentKeyCode))
            {
                canPush = true;
            }
        }

        if (_playable.time >= 37f && !ended)
        {
            _playable.time = 36f;
        }

        if (waitForPush && Input.GetKeyDown(KeyCode.Space))
        {
            if (Saves.CurrentSave != Saves.AllSaves.none)
            {
                Saves.Load(Saves.CurrentSave);
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    IEnumerator StartQTE()
    {
        started = true;
        currentKeyCode = Generate();
        kcText.text = currentKeyCode.ToString();
        Hint.SetActive(true);
        hintLoadImage.gameObject.SetActive(true);
        hintLoad = .5f;
        hintLoadImage.fillAmount = hintLoad;
        while (hintLoad is > 0 or < 1)
        {
            if (isPushing)
            {
                isPushing = false;
                hintLoad += clickValue;
                hintLoadImage.fillAmount = hintLoad;
            }
            else
            {
                hintLoad -= clickValue / 2;
                hintLoadImage.fillAmount = hintLoad;
            }

            yield return new WaitForSeconds(.1f);
            if (hintLoad is < 0 or > 1)
            {
                break;
            }
        }
        
        Hint.SetActive(false);
        hintLoadImage.gameObject.SetActive(false);
        if (hintLoad <= 0)
        {
            _playable.time = playerKillTime;
            _playable.Play();
            ended = true;
            wined = false;
        }
        else if (hintLoad >= 1)
        {
            _playable.time = zombieKillTime;
            _playable.Play();
            ended = true;
            wined = true;
        }
    }

    public void StartQuickTE()
    {
        StartCoroutine(StartQTE());
    }

    public void Lose()
    {
        if (!wined)
        {
            _playable.Pause();
            LoseMenu.SetActive(true);
            waitForPush = true;
            Saves.Save(Saves.AllSaves.CutSceneLose);
            PlayerPrefs.SetInt("Died", 1);
        }
    }

    public void Win()
    {
        if (wined)
        {
            _playable.Pause();
            PlayerPrefs.SetInt("Died", 0);
            Saves.Save(Saves.AllSaves.SixthFloor);
            Saves.CurrentSave = Saves.AllSaves.SixthFloor;
            SceneManager.LoadScene("Game");
        }
    }

    KeyCode Generate()
    {
        return keyCodes[Random.Range(0, keyCodes.Length)];
    }
}
