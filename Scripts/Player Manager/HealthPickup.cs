using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 1;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth ph = collision.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.Heal(healAmount);

                // Play pickup sound
                SoundManager.Instance.PlaySound3D("PickUp", transform.position);
                Destroy(gameObject);
            }
        }
    }
}
