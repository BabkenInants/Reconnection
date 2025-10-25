using UnityEngine;

public class Bullet : MonoBehaviour
{
    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.right * FindObjectOfType<PlayerGun>().currentGun.Config.force *
                                               FindObjectOfType<PlayerGun>().dir * 2f ;
        Destroy(gameObject, 30f);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.collider.CompareTag("Weapon") && !other.collider.CompareTag("Player"))
        {
            GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
            Destroy(gameObject, 2f);
        }
    }
}
