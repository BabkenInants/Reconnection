using System;
using System.Collections;
using UnityEngine;

public class ZombieAI : MonoBehaviour
{
    private float dir;
    private PlayerController pc;
    private PlayerGun pg;
    private Rigidbody2D rb;
    private directions lastDir;
    public float speed = 4;
    public int damage = 2;
    public float health = 30;
    public Animator anim;
    public bool hasPrefZomb;
    public ZombieAI prevZomb;
    private bool isAlive = true;
    private bool changedAnim;
    private bool canStart;
    private bool canAttack;

    private void Start()
    {
        pc = FindObjectOfType<PlayerController>();
        pg = FindObjectOfType<PlayerGun>();
        rb = GetComponent<Rigidbody2D>();
        if (PlayerPrefs.GetInt("StartZombs") == 1)
        {
            canStart = true;
        }
    }
    
    private enum directions
    {
        right,
        left,
        none
    }

    private void Update()
    {
        if (!hasPrefZomb || hasPrefZomb && !prevZomb.isAlive)
        {
            canStart = true;
        }
        
        if (pc.isAlive && isAlive && canStart && pc.canAttack)
        {
            if (pc.transform.position.x < transform.position.x)
            {
                dir = -1f;
            }
            else if (pc.transform.position.x > transform.position.x)
            {
                dir = 1f;
            }

            if (pg.hasGun && pc.firstLootCollected)
            {
                rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
                if (!changedAnim)
                {
                    anim.SetBool("IsWalking", true);
                    changedAnim = true;
                }
            }

            if (dir < 0 && lastDir == directions.right)
            {
                lastDir = directions.left;
                transform.localScale = new Vector3(-transform.localScale.x,
                    transform.localScale.y, transform.localScale.z);
            }
            else if (dir > 0 && lastDir == directions.left)
            {
                lastDir = directions.right;
                transform.localScale = new Vector3(transform.localScale.x,
                    transform.localScale.y, transform.localScale.z);
            }

            if (!changedAnim)
            {
                anim.SetBool("IsWalking", true);
                changedAnim = true;
            }
        }
    }

    IEnumerator AttackTimeOut()
    {
        while (canAttack)
        {
            yield return new WaitForSeconds(.2f);
            if(pc.isAlive)
                pc.health -= damage;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.collider.GetComponent<PlayerController>() && isAlive && pc.isAlive)
        {
            canAttack = true;
            StartCoroutine(AttackTimeOut());
        }
        
        else if (other.collider.GetComponent<Bullet>())
        {
            health -= pg.currentGun.Config.damageFromOneShot;
            Destroy(other.collider.gameObject);
            if (health <= 0)
            {
                anim.SetBool("IsWalking", false);
                anim.SetTrigger("Die");
                pg.zombiesKilled++;
                isAlive = false;
                GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.collider.GetComponent<PlayerController>())
        {
            canAttack = false;
        }
    }
}
