using UnityEngine;

public class EnemyController : MonoBehaviour
{

    public enum EnemyType
    {
        Basic,
        Fast,
        Tanky
    }

    public EnemyType enemyType = EnemyType.Basic;

    // Hit points (HP) for this enemy
    public int hitPoints = 2;
    private int currentHitPoints;

    // Movement speed multiplier used by EnemyMoverDown
    public float moveSpeedMultiplier = 1f;

    // Rewards
    public int pointsValue;

    void Start()
    {
        currentHitPoints = hitPoints;
    }

    void OnValidate()
    {
        // Set default stats based on enemy type
        switch (enemyType)
        {
            case EnemyType.Basic:
                hitPoints = 2;
                moveSpeedMultiplier = 1f;
                pointsValue = 10;
                break;
            case EnemyType.Fast:
                hitPoints = 1;
                moveSpeedMultiplier = 1.5f;
                pointsValue = 15;
                break;
            case EnemyType.Tanky:
                hitPoints = 3;
                moveSpeedMultiplier = 0.5f;
                pointsValue = 20;
                break;
        }
    }

    public void TakeDamage(int damage)
    {
        
        currentHitPoints -= damage;

        //play damage sound
        SoundManager.Instance.PlaySound3D("EnemyHit", transform.position);

        if (currentHitPoints <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        ScoreManager.instance.ChangeScore(pointsValue);

        Destroy(gameObject);
    }
}