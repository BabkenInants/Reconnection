using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>())
        {
            AudioManager.Instance.StopMusic();
            Saves.Instance.DeleteSave();
            SceneManager.LoadScene("Ending"); 
        }
    }
}