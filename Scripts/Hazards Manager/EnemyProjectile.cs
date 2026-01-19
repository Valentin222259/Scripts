using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed;
    public int damage = 1;
    public bool destroyOnHit = false;
    public int hitPoints = 1;
    public int currentHitPoints;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHitPoints = hitPoints;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "Boundary")
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.tag == "Player")
        {
            PlayerHealth ph = collision.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(damage);
            }

            if (destroyOnHit)
            {
                Destroy(gameObject);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHitPoints -= damage;
        if (currentHitPoints <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        SoundManager.Instance.PlaySound3D("EnemyDeath", transform.position);
        Destroy(gameObject);
    }
}
