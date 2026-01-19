using UnityEngine;
using UnityEngine.Rendering;

public class HazardSpawner : MonoBehaviour
{

    public GameObject hazards;
    public float spawnRate;
    public float spawnMax;
    public float spawnMin;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnRate = Random.Range(spawnMin, spawnMax);
    }

    // Update is called once per frame
    void Update()
    {
        spawnRate -= Time.deltaTime;
        if (spawnRate <= 0)
        {
            Instantiate(hazards, transform.position, Quaternion.identity);
            spawnRate = Random.Range(spawnMin, spawnMax);
        }
    }
}
