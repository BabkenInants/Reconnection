using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour, ISaveable
{
    public static PlayerController Instance;
    public bool isAlive { get; private set; } = true;
    public bool canMove = true;
    [SerializeField] AudioClip Music;
    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private float runningSpeed;
    [Header("SFX")]
    [SerializeField] private AudioSource walkingSFX;
    [SerializeField] private AudioSource runningSFX;
    [Header("UI")]
    [SerializeField] private GameObject loseScreen;
    [SerializeField] private GameObject PauseMenu;
    private Animator anim;
    private Rigidbody2D rb;
    private PlayerGun playerGun;
    private int health = 50;
    private float xInput;

    private void Awake()
    {
        //Singleton
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerGun = GetComponent<PlayerGun>();
        anim = GetComponent<Animator>();
        AudioManager.Instance.PlayMusic(Music);
    }

    private void Update()
    {
        //Reloading scene on death menu
        if (loseScreen.activeSelf && Input.GetKeyDown(KeyCode.Space))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        //Movement
        xInput = canMove ? Input.GetAxis("Horizontal") : 0;
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && xInput != 0;
        float currentSpeed = isRunning ? runningSpeed : speed;
        rb.linearVelocityX = xInput * currentSpeed;
        anim.SetBool("IsWalking", xInput != 0);
        anim.SetBool("IsRunning", isRunning);
        runningSFX.enabled = isRunning;
        walkingSFX.enabled = !isRunning && xInput != 0;

        //Player's direction
        if (xInput != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = xInput > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
            transform.localScale = scale;
            playerGun.dir = xInput > 0 ? 1 : -1;
        }

        //Pause Menu
        if (Input.GetKeyDown(KeyCode.P))
        {
            PauseMenu.SetActive(!PauseMenu.activeSelf);
            Time.timeScale = PauseMenu.activeSelf ? 0 : 1;
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && PauseMenu.activeSelf)
        {
            Time.timeScale = 1f;
            AudioManager.Instance.StopMusic();
            SceneManager.LoadScene("Menu");
        }
    }

    public bool GetDamage(int amount)
    {
        health -= health - amount >= 0 ? amount : health;
        isAlive = health > 0;
        if (!isAlive)
        {
            canMove = false;
            playerGun.canShoot = false;
            loseScreen.SetActive(true);
            return true;
        }
        return false;
    }

    public void SaveData(SaveData save){ Saves.current.playerHealth = health; }

    public void LoadData(SaveData save)
    {
        health = Saves.current.playerHealth;
        transform.position = (Vector3)save.playerPosition;
    }
}