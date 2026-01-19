using UnityEngine;

public class EnemyMoverDown : MonoBehaviour
{
    public float baseSpeed = 2.0f;
    public float destroyY = -6f;

    float currentSpeed;

    void Start()
    {
        currentSpeed = baseSpeed;

        EnemyController ec = GetComponent<EnemyController>();
        if (ec != null)
        {
            currentSpeed *= ec.moveSpeedMultiplier;
        }
    }

    void Update()
    {
        transform.Translate(Vector3.down * currentSpeed * Time.deltaTime);

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}
