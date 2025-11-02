using System.Collections;
using UnityEngine;

public class ZombieAI : MonoBehaviour
{
    [SerializeField] private float speed = 4;
    [SerializeField] private int damage = 2;
    [SerializeField] private float health = 30;
    [SerializeField] private Animator anim;
    [SerializeField] private ZombieAI prevZomb;
    private bool isAlive = true;
    private PlayerController pc;
    private Rigidbody2D rb;
    private bool changedAnim;
    private IEnumerator attackCoroutine;

    private void Start()
    {
        pc = PlayerController.Instance;
        rb = GetComponent<Rigidbody2D>();
    }

    public void GetDamage(int amount)
    {
        if (health <= 0) return;
        health -= amount >= 0 ? amount : health;
        if (health <= 0)
        {
            anim.SetBool("IsWalking", false);
            anim.SetTrigger("Die");
            isAlive = false;
            GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
        }
    }

    private void Update()
    {
        if (prevZomb && prevZomb.isAlive) return;
        if (pc.isAlive && isAlive)
        {
            rb.linearVelocity = Vector2.right * speed;
            if (!changedAnim)
            {
                anim.SetBool("IsWalking", true);
                changedAnim = true;
            }
        }
    }

    private IEnumerator AttackRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(.2f);
            if (pc.GetDamage(damage)) break;
        }
        attackCoroutine = null;
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.collider.GetComponent<PlayerController>() && isAlive && pc.isAlive && attackCoroutine == null)
        {
            attackCoroutine = AttackRoutine();
            StartCoroutine(attackCoroutine);
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.collider.GetComponent<PlayerController>() && attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
    }
}