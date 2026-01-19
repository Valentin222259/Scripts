using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 1;

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // If bullet hits enemy, damage it using health system
        if (collision.CompareTag("Enemy"))
        {
            EnemyController ec = collision.GetComponent<EnemyController>();
            if (ec != null)
            {
                ec.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}