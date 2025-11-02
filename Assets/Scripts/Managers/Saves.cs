using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;

public class Saves : MonoBehaviour
{
    public static Saves Instance;
    public static SaveData current;
    private string path;

    private void Awake()
    {
        path = Application.persistentDataPath + "/save.json";
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    private void Start() => LoadGame();

    public void SaveGame(Checkpoints checkpoint)
    {
        current.checkpoint = checkpoint;
        foreach (var saveable in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (saveable is ISaveable s)
                s.SaveData(current);
        string json = JsonUtility.ToJson(current, true);
        File.WriteAllText(path, json);
    }

    public void LoadGame(bool isLoadedFromMenu = false)
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            current = JsonUtility.FromJson<SaveData>(json);
            foreach (var saveable in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (saveable is ISaveable s)
                    s.LoadData(current);
            Debug.Log(json);
            if (isLoadedFromMenu)
                SceneManager.LoadScene(current.checkpoint == Checkpoints.CutSceneLose ? "Starting Cutscene" : "Game");
        }
        else
            current = new SaveData();
    }

    public bool SaveExists() => File.Exists(path);

    public void DeleteSave()
    {
        if (File.Exists(path)) File.Delete(path);
    }

    public enum Checkpoints
    {
        none, CutSceneLose, Game
    }
}

public interface ISaveable
{
    public void SaveData(SaveData save);
    public void LoadData(SaveData save);
}