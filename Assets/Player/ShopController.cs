using UnityEngine;

/// <summary>
/// ShopController — Điều khiển việc mở/đóng giao diện cửa hàng (Shop).
/// Script này được gắn vào một GameObject trung gian và được liên kết
/// với nút "SHOP" ở màn hình Menu chính thông qua sự kiện OnClick().
/// </summary>
public class ShopController : MonoBehaviour
{
    [Tooltip("Panel giao diện cửa hàng (ShoppingPanel) — sẽ được bật lên khi mở shop")]
    public GameObject shoppingPanel;

    [Tooltip("Panel giao diện menu chính (MenuPanel) — sẽ bị tắt đi khi mở shop")]
    public GameObject menuPanel;

    /// <summary>
    /// Mở cửa hàng: ẩn MenuPanel và hiện ShoppingPanel.
    /// Hàm này được gọi bởi sự kiện OnClick() của nút "SHOP" trên Menu.
    /// </summary>
    public void OpenShop()
    {
        Debug.Log("OpenShop called");

        // Ẩn menu chính để nhường chỗ cho giao diện shop
        menuPanel.SetActive(false);

        // Hiện giao diện cửa hàng
        shoppingPanel.SetActive(true);
    }

    /// <summary>
    /// Đóng cửa hàng: ẩn ShoppingPanel và hiện lại MenuPanel.
    /// Hàm này được gọi bởi sự kiện OnClick() của nút "Close/Back" trong shop.
    /// </summary>
    public void CloseShop()
    {
        // Ẩn giao diện cửa hàng
        shoppingPanel.SetActive(false);

        // Hiện lại menu chính
        menuPanel.SetActive(true);
    }
}