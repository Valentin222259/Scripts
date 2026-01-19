using UnityEngine;

public class OpenShopButton : MonoBehaviour
{
    public ShopManager shopManager;

    void Update()
    {
        // daca apesi T → incearca sa deschizi shop-ul
        if (Input.GetKeyDown(KeyCode.T))
        {

            // NU deschide dacă shop-ul e deja deschis
            if (ShopManager.isShopOpen)
                return;

            // deschide shop-ul
            shopManager.OpenShop();
        }
    }
}
