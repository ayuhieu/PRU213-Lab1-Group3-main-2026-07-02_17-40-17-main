using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// SkinShopItemUI — Quản lý giao diện của một ô skin trong cửa hàng.
/// Mỗi ô skin hiển thị: ảnh nhân vật, giá tiền, trạng thái (LOCKED/AVAILABLE/OWNED/EQUIPPED).
/// Chứa logic mua skin (BuySkin) và chọn sử dụng skin (UseSkin).
/// </summary>
public class SkinShopItemUI : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Ảnh hiển thị nhân vật của skin này")]
    public Image skinImage;

    [Tooltip("Biểu tượng khóa — hiện khi người chơi chưa đủ tiền mua")]
    public GameObject lockIcon;

    [Tooltip("Nút Mua — chỉ hiện khi người chơi đủ tiền và chưa sở hữu skin")]
    public Button buyButton;

    [Tooltip("Nút Sử Dụng — hiện khi người chơi đã sở hữu skin và chưa đang dùng")]
    public Button useButton;

    [Tooltip("Chữ hiển thị giá tiền (FREE nếu giá = 0)")]
    public TextMeshProUGUI priceText;

    [Tooltip("Chữ hiển thị trạng thái: LOCKED / AVAILABLE / OWNED / EQUIPPED / DEFAULT")]
    public TextMeshProUGUI statusText;

    // Dữ liệu của skin này (tên, sprite, giá, trạng thái sở hữu)
    private SkinData skinData;

    // Tham chiếu đến ShopManager để gọi các chức năng mua, lưu, làm mới
    private ShopManager shopManager;

    /// <summary>
    /// Khởi tạo ô skin với dữ liệu và liên kết với ShopManager.
    /// Được gọi bởi ShopManager.GenerateShopItems() khi sinh danh sách skin.
    /// </summary>
    /// <param name="data">Dữ liệu của skin (tên, sprite, giá, trạng thái sở hữu)</param>
    /// <param name="manager">Tham chiếu đến ShopManager để xử lý mua/lưu</param>
    public void Setup(SkinData data, ShopManager manager)
    {
        skinData = data;
        shopManager = manager;

        // Gán sprite (ảnh nhân vật) của skin lên ô hiển thị
        if (skinImage != null)
            skinImage.sprite = skinData.skinSprite;

        // Hiển thị giá tiền — nếu giá = 0 thì ghi "FREE"
        if (priceText != null)
            priceText.text = skinData.price == 0 ? "FREE" : skinData.price.ToString();

        // Đăng ký sự kiện click cho nút Mua
        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners(); // Xóa listener cũ tránh bị trùng lặp
            buyButton.onClick.AddListener(BuySkin);
        }

        // Đăng ký sự kiện click cho nút Sử Dụng
        if (useButton != null)
        {
            useButton.onClick.RemoveAllListeners(); // Xóa listener cũ tránh bị trùng lặp
            useButton.onClick.AddListener(UseSkin);
        }

        // Cập nhật giao diện hiển thị ngay lần đầu
        RefreshUI();
    }

    /// <summary>
    /// Cập nhật lại toàn bộ giao diện của ô skin dựa trên trạng thái hiện tại.
    /// Được gọi khi: khởi tạo, sau khi mua skin, sau khi chọn skin.
    /// </summary>
    public void RefreshUI()
    {
        bool owned = SkinManager.Instance != null && SkinManager.Instance.IsOwned(skinData.skinName);  // Người chơi đã sở hữu chưa?
        bool canBuy   = shopManager.GetTreasure() >= skinData.price; // Đủ tiền để mua chưa?
        bool isCurrent = shopManager.GetCurrentSkin() == skinData.skinName; // Đang được trang bị?

        // Biểu tượng khóa: hiện khi chưa sở hữu, có giá, và không đủ tiền mua
        if (lockIcon != null)
            lockIcon.SetActive(!owned && skinData.price > 0 && !canBuy);

        // Nút Mua: hiện khi chưa sở hữu, có giá, và đủ tiền mua
        if (buyButton != null)
        {
            // Nếu nút Mua chính là GameObject này (root) → không ẩn cả ô skin, chỉ vô hiệu hóa
            if (buyButton.gameObject == gameObject)
                buyButton.interactable = !owned && skinData.price > 0 && canBuy;
            else
                buyButton.gameObject.SetActive(!owned && skinData.price > 0 && canBuy);
        }

        // Nút Sử Dụng: hiện khi đã sở hữu (hoặc miễn phí) và chưa đang dùng
        if (useButton != null)
        {
            // Nếu nút Sử Dụng chính là GameObject này (root) → không ẩn cả ô skin, chỉ vô hiệu hóa
            if (useButton.gameObject == gameObject)
                useButton.interactable = (owned || skinData.price == 0) && !isCurrent;
            else
                useButton.gameObject.SetActive((owned || skinData.price == 0) && !isCurrent);
        }

        // Cập nhật chữ trạng thái
        if (statusText != null)
        {
            if (isCurrent)
                statusText.text = "EQUIPPED";   // Đang được trang bị
            else if (skinData.price == 0)
                statusText.text = "DEFAULT";    // Skin mặc định miễn phí
            else if (owned)
                statusText.text = "OWNED";      // Đã sở hữu
            else if (canBuy)
                statusText.text = "AVAILABLE";  // Đủ tiền để mua
            else
                statusText.text = "LOCKED";     // Chưa đủ tiền
        }
    }

    /// <summary>
    /// Xử lý logic mua skin khi người chơi bấm nút Mua.
    /// Trừ tiền, đánh dấu đã sở hữu, lưu dữ liệu, cập nhật toàn bộ giao diện shop.
    /// </summary>
    private void BuySkin()
    {
        // Nếu đã sở hữu rồi thì không làm gì
        if (skinData.owned) return;

        // Thử trừ tiền — nếu đủ tiền mới cho mua
        if (shopManager.SpendTreasure(skinData.price))
        {
            skinData.owned = true;
            shopManager.SaveSkinData();
            //shopManager.SetCurrentSkin(skinData.skinName); // Tự động trang bị sau khi mua
            shopManager.RefreshAllItems();
        }
    }

    /// <summary>
    /// Xử lý logic chọn sử dụng skin khi người chơi bấm nút Sử Dụng.
    /// Lưu tên skin đang được chọn vào PlayerPrefs và làm mới giao diện.
    /// </summary>
    private void UseSkin()
    {
        if (!skinData.owned && skinData.price > 0) return;

        shopManager.SetCurrentSkin(skinData.skinName);
        shopManager.RefreshAllItems();

    }
}