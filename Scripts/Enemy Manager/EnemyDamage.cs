using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 1;
    public bool destroyOnHit = false;


    void OnTriggerEnter2D(Collider2D collision)
    {
        // If enemy hits player, damage player
        if (collision.CompareTag("Player"))
        {
            PlayerHealth ph = collision.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(damage);
                // play damage sound
                SoundManager.Instance.PlaySound3D("PlayerHit", transform.position);
            }

            if (destroyOnHit)
            {
                //play death sound
               SoundManager.Instance.PlaySound3D("EnemyDeath", transform.position);
                Destroy(gameObject);
            }
        }
    }
}
