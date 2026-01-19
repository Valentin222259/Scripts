using UnityEngine;
using TMPro;
using JetBrains.Annotations;
using UnityEngine.UIElements;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;
    public int maxShield = 3;
    public int currentShield;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI shieldText;
    public GameObject gameOverPanel;



    public bool isGameOver = false;

    void Start()
    {
        currentHealth = maxHealth;
        currentShield = 0;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (currentShield > 0)
        {
            int shieldDamage = Mathf.Min(damage, currentShield);
            currentShield -= shieldDamage;
            int remainingDamage = damage - shieldDamage;
            
            if (remainingDamage > 0)
                currentHealth -= remainingDamage;
        }
        else
        {
            currentHealth -= damage;
        }

        // Play damage sound
        SoundManager.Instance.PlaySound3D("PlayerHit", transform.position);

        UpdateHealthUI();
        GameOver();
        
    }

    public void GameOver()
    {
        if (currentHealth <= 0)
        {
            isGameOver = true;
            Time.timeScale = 0;
            gameOverPanel.SetActive(true);
            // Play death sound
            SoundManager.Instance.PlaySound3D("PlayerDeath", transform.position);
            ScoreManager.instance.HighScoreUpdate();
            Destroy(gameObject);
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UpdateHealthUI();
    }

    public void AddShield(int amount)
    {
        currentShield = Mathf.Clamp(currentShield + amount, 0, maxShield);
        UpdateHealthUI();
    }

    public void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = $"<color=#FF0000>HP: {currentHealth}</color>";

        if (shieldText != null)
            shieldText.text = $"<color=#00FFFF>Shield: {currentShield}</color>";
    }
}
