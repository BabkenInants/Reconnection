using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMenu : MonoBehaviour
{
    //Used for loading menu after cutscene
    public void BTM() =>
        SceneManager.LoadScene("Menu");
}