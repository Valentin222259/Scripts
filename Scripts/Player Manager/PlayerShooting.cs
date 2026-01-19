using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.15f;
    private float nextFireTime = 0f;


    void Update()
    {
        if (ShopManager.isShopOpen)
            return;

        if (Time.timeScale == 0f)
            return;

        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            
            // Play shoot sound
            SoundManager.Instance.PlaySound3D("Shooting", transform.position);
        }
    }
    
}
