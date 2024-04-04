using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menu : MonoBehaviour
{
    public AudioSource hover;
    public AudioSource select;
    public Button continueBtn;
    public void NewGame()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("Starting Cutscene");
    }
    public void Continue()
    {
        if(PlayerPrefs.HasKey("SaveIndex"))
            Saves.Load(Saves.IndexToSave(PlayerPrefs.GetInt("SaveIndex")));
    }

    private void Start()
    {
        if (!PlayerPrefs.HasKey("SaveIndex"))
        {
            continueBtn.interactable = false;
        }
    }

    public void HoverSound()
    {
        hover.enabled = false;
        hover.enabled = true;
    }

    public void SelectSound()
    {
        select.enabled = false;
        select.enabled = true;
    }

    public void Quit()
    {
        Application.Quit();
    }
}
