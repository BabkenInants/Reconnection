using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("PlayerConfig")]
    [SerializeField] private float speed;
    [SerializeField] private float runningSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float checkRadius;
    [SerializeField] private LayerMask groundLayer;
    public Transform feetPos;
    public Animator anim;
    public AudioSource walkingSounds;
    public AudioSource runningSounds;
    public AudioSource jumpingSound;
    [Header("For Disabling Controls")]
    public bool canMove = true;
    public bool canWalk = true;
    public bool canJump = true;
    public bool canRun = true;
    [Header("Interactive Objects")]
    public GameObject noteText;
    public GameObject gunBoxText;
    public GameObject lootText;
    [Header("Loots")] 
    public GameObject SGImage;
    public GameObject MPImage;
    public Text SGText;
    public Text MPText;
    [Header("Health")] 
    public bool isAlive = true;
    public int health = 50;
    public GameObject loseScreen;
    public GameObject PauseMenu;
    private bool waitingForPush;
    
    //For controlls
    private Rigidbody2D rb;
    private float x;
    private directions lastDirection;
    private PlayerGun playerGun;
    private float currentSpeed;
    private bool isGrounded;
    //Interactive Objects
    //Notes
    private Note note;
    //GunBoxes
    private GunBox gunBox;
    //Loot
    private Loot loot;
    public bool firstLootCollected;
    public bool canAttack;
    public GameObject unvisiblewall2;
    public GameObject unvisiblewall3;

    private enum directions
    {
        right,
        left,
        none
    }
    
    private void Start()
    {
        Debug.Log(PlayerPrefs.GetInt("SaveIndex"));
        rb = GetComponent<Rigidbody2D>();
        playerGun = GetComponent<PlayerGun>();
        if (PlayerPrefs.HasKey("PlayerX") && PlayerPrefs.HasKey("PlayerY"))
        {
            transform.position = new Vector3(PlayerPrefs.GetFloat("PlayerX"), PlayerPrefs.GetFloat("PlayerY"), 0f);
        }

        if (PlayerPrefs.GetInt("HasShotGun") == 1)
        {
            playerGun.hasShotGun = true;
            playerGun.ShotGun.bullets = PlayerPrefs.GetInt("ShotGunBullets");
            playerGun.shotGunBullets = PlayerPrefs.GetInt("ShotGunBulletsInv");
            playerGun.hasGun = true;
        }

        if (PlayerPrefs.GetInt("SaveIndex") >= 4)
        {
            playerGun.currentGun = playerGun.ShotGun;
            playerGun.hasGun = true;
            playerGun.SetGun(playerGun.ShotGun.Config.type, playerGun.ShotGun.bullets);
        }

        if (PlayerPrefs.GetInt("HasMP5") == 1)
        {
            playerGun.hasMP5 = true;
            playerGun.hasGun = true;
            playerGun.MP5.bullets = PlayerPrefs.GetInt("MP5Bullets");
            playerGun.mp5Bullets = PlayerPrefs.GetInt("MP5BulletsInv");
        }
        if(Saves.IndexToSave(PlayerPrefs.GetInt("SaveIndex")) == Saves.AllSaves.FirstFloor)
            unvisiblewall2.SetActive(true);
        else if (Saves.IndexToSave(PlayerPrefs.GetInt("SaveIndex")) == Saves.AllSaves.Underground)
            unvisiblewall3.SetActive(true);
        
    }

    private void Update()
    {
        if (health > 0)
        {
            isAlive = true;
        }
        else
        {
            isAlive = false;
            canMove = false;
            playerGun.canShoot = false;
            loseScreen.SetActive(true);
            waitingForPush = true;
        }

        if (waitingForPush && Input.GetKeyDown(KeyCode.Space))
        {
            Saves.Load(Saves.IndexToSave(PlayerPrefs.GetInt("SaveIndex")));
        }
        
        if (canMove)
        {
            canWalk = true;
            canJump = true;
            canRun = true;
        }
        else
        {
            canWalk = false;
            canJump = false;
            canRun = false;
        }

        //moving player
        if (canWalk)
        {
            x = Input.GetAxis("Horizontal");
            rb.linearVelocity = new Vector2(x * currentSpeed, rb.linearVelocity.y);
        }
        else
        {
            x = 0;
            rb.linearVelocity = new Vector2();
        }

        //walking/running animations
        if (x != 0)
        {
            if (Input.GetKey(KeyCode.LeftShift) && canMove)
            {
                anim.SetBool("IsWalking", true);
                anim.SetBool("IsRunning", true);
                currentSpeed = runningSpeed;
                runningSounds.enabled = true;
                walkingSounds.enabled = false;
            }
            else if(canMove)
            {
                anim.SetBool("IsWalking", true);
                anim.SetBool("IsRunning", false);
                currentSpeed = speed;
                runningSounds.enabled = false;
                walkingSounds.enabled = true;
            }
        }
        else
        {
            anim.SetBool("IsWalking", false);
            anim.SetBool("IsRunning", false);
            runningSounds.enabled = false;
            walkingSounds.enabled = false;
        }

        //jump
        isGrounded = Physics2D.OverlapCircle(feetPos.position, checkRadius, groundLayer);
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && canJump)
        {
            anim.SetTrigger("Jump");
            isGrounded = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpingSound.enabled = false;
            jumpingSound.enabled = true;
        }

        //Player direction
        if (x < 0 && lastDirection == directions.right)
        {
            lastDirection = directions.left;
            transform.localScale = new Vector3(-transform.localScale.x,
                transform.localScale.y, transform.localScale.z);
            playerGun.dir = -1;
        }
        else if (x > 0 && lastDirection == directions.left)
        {
            lastDirection = directions.right;
            transform.localScale = new Vector3(-transform.localScale.x,
                transform.localScale.y, transform.localScale.z);
            playerGun.dir = 1;
        }

        //Note
        if (noteText.activeSelf || note && note.Image.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.E) && !note.Image.activeSelf)
            {
                note.Image.SetActive(true);
                canMove = false;
                playerGun.canShoot = false;
                noteText.SetActive(false);
            }
            else if (note.Image.activeSelf)
            {
                if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape))
                {
                    note.Image.SetActive(false);
                    canMove = true;
                    playerGun.canShoot = true;
                    noteText.SetActive(true);
                }
            }
        }
        
        //GunBox
        if (gunBoxText.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                playerGun.SetGun(gunBox.gun, gunBox.magazineSize);
                gunBox.gunIsTaken = true;
                gunBoxText.SetActive(false);
                gunBox = null;
            }
        }
        
        //Loot
        if (lootText.activeSelf && !loot.isLooted && Input.GetKeyDown(KeyCode.F))
        {
            firstLootCollected = true;
            loot.isLooted = true;
            lootText.SetActive(false);
            Loot.items[] items = loot.loots;
            int totalShotGun = 0;
            int totalMP5 = 0;
            
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] == Loot.items.ShotGunBullets)
                {
                    playerGun.shotGunBullets += 6;
                    totalShotGun += 6;
                }
                else if (items[i] == Loot.items.MP5Bullets)
                {
                    playerGun.mp5Bullets += 30;
                    totalMP5 += 30;
                }
            }
            SGImage.SetActive(true);
            SGText.text = totalShotGun.ToString();
            MPImage.SetActive(true);
            MPText.text = totalMP5.ToString();
            StartCoroutine(disableLootImages());
            if (playerGun.currentGun == playerGun.ShotGun)
            {
                playerGun.MagazineSize.text = playerGun.shotGunBullets.ToString();
                playerGun.CurrentBullets.text = playerGun.ShotGun.bullets + "/";
            }
            else if (playerGun.currentGun == playerGun.MP5)
            {
                playerGun.MagazineSize.text = playerGun.mp5Bullets.ToString();
                playerGun.CurrentBullets.text = playerGun.MP5.bullets + "/";
            } 
        }

        if (Input.GetKeyDown(KeyCode.P) && !PauseMenu.activeSelf)
        {
            Time.timeScale = 0f;
            PauseMenu.SetActive(true);
        }
        else if (Input.GetKeyDown(KeyCode.Space) && PauseMenu.activeSelf)
        {
            Time.timeScale = 1f;
            PauseMenu.SetActive(false);
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && PauseMenu.activeSelf)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Menu");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Note
        if (other.GetComponent<Note>())
        {
            noteText.SetActive(true);
            note = other.GetComponent<Note>();
        }
        //GunBox
        else if (other.GetComponent<GunBox>() && !other.GetComponent<GunBox>().gunIsTaken)
        {
            gunBoxText.SetActive(true);
            gunBox = other.GetComponent<GunBox>();
        }
        //Loot
        else if (other.GetComponent<Loot>() && !other.GetComponent<Loot>().isLooted)
        {
            lootText.SetActive(true);
            loot = other.GetComponent<Loot>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        //Note
        if (other.GetComponent<Note>())
        {
            noteText.SetActive(false);
            note = null;
        }
        //GunBox
        else if (other.GetComponent<GunBox>())
        {
            gunBoxText.SetActive(false);
            gunBox = null;
        }
        //Loots
        else if(other.GetComponent<Loot>())
        {
            lootText.SetActive(false);
            loot = null;
        }
    }

    IEnumerator disableLootImages()
    {
        yield return new WaitForSeconds(4f);
        SGImage.SetActive(false);
        MPImage.SetActive(false);
    }
}
