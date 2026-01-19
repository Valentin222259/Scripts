using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    float shipBoundaryRadius = 0.5f;

    void Update()
    {
        if (ShopManager.isShopOpen)
            return;

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        
        Vector3 direction = new Vector3(horizontalInput, verticalInput, 0f).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;

        Vector3 pos = transform.position;

        float screenRatio = (float)Screen.width / Screen.height;
        float orthographicSize = Camera.main.orthographicSize;
        float widthOrtho = orthographicSize * screenRatio;

        // X-axis boundaries
        if (pos.x + shipBoundaryRadius > widthOrtho)
            pos.x = widthOrtho - shipBoundaryRadius;

        if (pos.x - shipBoundaryRadius < -widthOrtho)
            pos.x = -widthOrtho + shipBoundaryRadius;

        // Y-axis boundaries
        if (pos.y + shipBoundaryRadius > orthographicSize)
            pos.y = orthographicSize - shipBoundaryRadius;

        if (pos.y - shipBoundaryRadius < -orthographicSize)
            pos.y = -orthographicSize + shipBoundaryRadius;

        transform.position = pos;
    }
}
