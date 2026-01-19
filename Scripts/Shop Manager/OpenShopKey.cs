using UnityEngine;

public class OpenShopKey : MonoBehaviour
{
    public ShopManager shopManager;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {

            shopManager.OpenShop();
        }
    }
}
