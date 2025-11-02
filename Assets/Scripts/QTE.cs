using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class QTE : MonoBehaviour
{
    [SerializeField] private KeyCode[] keyCodes = {KeyCode.Space, KeyCode.Q, KeyCode.E, KeyCode.F};
    [SerializeField] private GameObject Hint;
    [SerializeField] private Image hintLoadImage;
    [SerializeField] private Text hintKeycodeText;
    [SerializeField] private float clickValue;
    [SerializeField] private float playerKillTime;
    [SerializeField] private float zombieKillTime;
    [SerializeField] private float respawnTime;
    [SerializeField] private GameObject LoseMenu;
    private float hintLoadAmount;
    private KeyCode currentKeyCode = KeyCode.None;
    private PlayableDirector _playableDirector;
    private bool isPressing;
    private bool waitForRestart; //Waiting for space after dying
    private bool playerWon;
    private bool finished;

    private void Start()
    {
        if(AudioManager.Instance) AudioManager.Instance.StopMusic();
        _playableDirector = GetComponent<PlayableDirector>();
        if (Saves.current.checkpoint == Saves.Checkpoints.CutSceneLose)
            _playableDirector.time = respawnTime;
    }

    private void Update()
    {
        if (currentKeyCode != KeyCode.None && Input.GetKeyDown(currentKeyCode))
            isPressing = true;

        if (_playableDirector.time >= 37f && !finished)
            _playableDirector.time = 36f;

        if (waitForRestart && Input.GetKeyDown(KeyCode.Space))
        {
            finished = false;
            playerWon = false;
            waitForRestart = false;
            _playableDirector.Pause();
            _playableDirector.time = respawnTime;
            _playableDirector.Play();
            LoseMenu.SetActive(false);
        }
    }

    IEnumerator StartQTE()
    {
        currentKeyCode = keyCodes[Random.Range(0, keyCodes.Length)];
        hintKeycodeText.text = currentKeyCode.ToString();
        Hint.SetActive(true);
        hintLoadAmount = .5f;
        hintLoadImage.fillAmount = hintLoadAmount;
        while (hintLoadAmount is > 0 and < 1)
        {
            yield return new WaitForSeconds(.1f);
            hintLoadAmount += isPressing ? clickValue : -clickValue / 2;
            hintLoadImage.fillAmount = hintLoadAmount;
            isPressing = false;
        }
        Hint.SetActive(false);
        _playableDirector.time = hintLoadAmount <= 0 ? playerKillTime : zombieKillTime;
        finished = true;
        playerWon = hintLoadAmount > 0;
        _playableDirector.Play();
    }

    //Function for starting QTE from Timeline
    public void StartQuickTE() =>
        StartCoroutine(StartQTE());

    public void Lose()
    {
        if (finished && playerWon) return;
        _playableDirector.Pause();
        LoseMenu.SetActive(true);
        Saves.Instance.SaveGame(Saves.Checkpoints.CutSceneLose);
        waitForRestart = true;
    }

    public void Win()
    {
        if (finished && !playerWon) return;
        Saves.current.playerPosition = new Vector2(13.68f, -1.166f);
        _playableDirector.Pause();
        Saves.Instance.SaveGame(Saves.Checkpoints.Game);
        SceneManager.LoadScene("Game");
    }
}