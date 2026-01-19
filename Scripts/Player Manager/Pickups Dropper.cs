using UnityEngine;
using System.Collections;

public class PickupsDropper : MonoBehaviour
{
    public GameObject[] pickupPrefabs;  // Array of pickup types (Health, Shield)
    public float delayAfterCollection = 2.5f;  // Delay after pickup is collected
    public float dropY = 6f;
    public float dropMargin = 0.5f;

    private float screenWidth;
    private GameObject currentPickup;

    void Start()
    {
        CalculateScreenBounds();
        SpawnPickup();
    }

    void CalculateScreenBounds()
    {
        float screenRatio = (float)Screen.width / Screen.height;
        float orthographicSize = Camera.main.orthographicSize;
        screenWidth = orthographicSize * screenRatio;
    }

    void SpawnPickup()
    {
        if (pickupPrefabs == null || pickupPrefabs.Length == 0)
            return;

        GameObject pickupPrefab = pickupPrefabs[Random.Range(0, pickupPrefabs.Length)];
        float maxX = screenWidth - dropMargin;
        float minX = -screenWidth + dropMargin;
        float x = Random.Range(minX, maxX);
        Vector3 pos = new Vector3(x, dropY, 0f);
        
        currentPickup = Instantiate(pickupPrefab, pos, Quaternion.identity);
        
        // Start monitoring for collection
        StartCoroutine(WaitForCollection());
    }

    IEnumerator WaitForCollection()
    {
        // Wait until pickup is collected (destroyed)
        while (currentPickup != null)
        {
            yield return null;
        }

        // Delay before spawning next pickup
        yield return new WaitForSeconds(delayAfterCollection);

        // Spawn next pickup
        SpawnPickup();
    }
}
