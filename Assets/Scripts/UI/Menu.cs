using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] AudioClip musicClip;
    [SerializeField] AudioClip buttonSelectClip;
    [SerializeField] Button continueBtn;

    private void Start()
    {
        if (!Saves.Instance.SaveExists())
        {
            continueBtn.interactable = false;
            continueBtn.GetComponentInChildren<Text>().color = new Color(116f / 255f, 116f / 255f, 116f / 255f);
            continueBtn.GetComponent<MenuButton>().enabled = false;
        }
        AudioManager.Instance.PlayMusic(musicClip);
    }

    public void NewGame()
    {
        AudioManager.Instance.PlaySFX(buttonSelectClip);
        Saves.Instance.DeleteSave();
        SceneManager.LoadScene("Starting Cutscene");
    }

    public void Continue()
    {
        AudioManager.Instance.PlaySFX(buttonSelectClip);
        AudioManager.Instance.StopMusic();
        Saves.Instance.LoadGame(true);
    }

    public void Quit() 
    {
        AudioManager.Instance.PlaySFX(buttonSelectClip);
        Application.Quit(); 
    }
}