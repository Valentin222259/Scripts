using UnityEngine;

public class PickupMoverDown : MonoBehaviour
{
    public float baseSpeed = 2f;
    public float destroyY = -6f;

    void Update()
    {
        transform.Translate(Vector3.down * baseSpeed * Time.deltaTime);

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}