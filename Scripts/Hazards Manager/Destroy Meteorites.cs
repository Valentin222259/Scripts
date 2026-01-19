using UnityEngine;

public class DestroyMeteorites : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "bullet")
        {
            //play damage sound
            SoundManager.Instance.PlaySound3D("MeteoriteHit", transform.position);
            Destroy(gameObject);
        }
    }
}
