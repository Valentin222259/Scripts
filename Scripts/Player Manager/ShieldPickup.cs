using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    public int shieldAmount = 1;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth ph = collision.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.AddShield(shieldAmount);

                // Play pickup sound
                SoundManager.Instance.PlaySound3D("PickUp", transform.position);

                Destroy(gameObject);
            }
        }
    }
}