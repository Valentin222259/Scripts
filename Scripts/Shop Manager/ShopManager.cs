using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public GameObject shopPanel;
    public PlayerHealth playerHealth;

    public TextMeshProUGUI messageText;
    
    [Header("Cost Display")]
    public TextMeshProUGUI costHPText;
    public TextMeshProUGUI costShieldText;
    public TextMeshProUGUI costWeaponText;

    [Header("HP Upgrade")]
    public int costHP = 20;
    private int hpUpgradeCount = 0;
    private const int maxHPUpgrades = 2;
    private const int hpPriceIncrease = 50;

    [Header("Shield Purchase")]
    public int costShield = 500;
    private const int shieldPriceIncrease = 100;

    [Header("Weapon")]
    public int costWeapon = 50;

    public static bool isShopOpen = false;

    void Start()
    {
        shopPanel.SetActive(false);
        messageText.text = "Shop";
        UpdateCostDisplay();
    }

    public void OpenShop()
    {
        isShopOpen = true;
        shopPanel.SetActive(true);
        Time.timeScale = 0f;
        messageText.text = "";
        UpdateCostDisplay();
    }

    public void CloseShop()
    {
        isShopOpen = false;
        shopPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // ---------------------------
    //       CUMPĂRĂTURI
    // ---------------------------

    public void BuyHP()
    {
        // Check if already maxed out
        if (hpUpgradeCount >= maxHPUpgrades)
        {
            messageText.text = "HP-ul este maxim!";
            return;
        }

        if (ScoreManager.instance.SpendPoints(costHP))
        {
            playerHealth.maxHealth++;
            playerHealth.currentHealth = Mathf.Min(playerHealth.currentHealth + 1, playerHealth.maxHealth);
            playerHealth.UpdateHealthUI();

            hpUpgradeCount++;
            costHP += hpPriceIncrease;
            UpdateCostDisplay();

            messageText.text = $"Ai cumpărat HP! ({hpUpgradeCount}/{maxHPUpgrades})";
        }
        else
        {
            messageText.text = "Nu ai destule puncte!";
            return;
        }
    }

    public void BuyShield()
    {
        if (!ScoreManager.instance.SpendPoints(costShield))
        {
            messageText.text = "Nu ai destule puncte!";
            return;
        }

        playerHealth.currentShield = Mathf.Min(playerHealth.currentShield + 1, playerHealth.maxShield);
        playerHealth.UpdateHealthUI();
        
        costShield += shieldPriceIncrease;
        UpdateCostDisplay();
        
        messageText.text = "Ai cumpărat Shield!";
    }

    public void BuyWeapon()
    {
        if (!ScoreManager.instance.SpendPoints(costWeapon))
        {
            messageText.text = "Nu ai destule puncte!";
            return;
        }

        messageText.text = "Ai cumpărat armă!";
    }

    void UpdateCostDisplay()
    {
        if (costHPText != null)
            costHPText.text = costHP.ToString();
        
        if (costShieldText != null)
            costShieldText.text = costShield.ToString();
        
        if (costWeaponText != null)
            costWeaponText.text = costWeapon.ToString();
    }

    void Update()
    {
        if (isShopOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseShop();
        }
    }
}
