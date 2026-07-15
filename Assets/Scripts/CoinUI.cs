using UnityEngine;
using TMPro;

/// <summary>
/// CoinUI — Hiển thị số lượng Xu (Treasure) hiện tại lên màn hình.
/// Yêu cầu GameObject phải có component TextMeshProUGUI.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class CoinUI : MonoBehaviour
{
    [Tooltip("Tiền tố hiển thị trước số lượng xu, ví dụ: 'x ' hoặc '💰 '")]
    public string prefix = "x ";

    private TextMeshProUGUI coinText;

    private void Awake()
    {
        coinText = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        // Đăng ký sự kiện lắng nghe sự thay đổi của xu
        TreasureManager.OnTreasureChanged += UpdateCoinText;

        // Cập nhật giá trị ban đầu
        if (TreasureManager.Instance != null)
        {
            UpdateCoinText(TreasureManager.Instance.Treasure);
        }
    }

    private void OnDestroy()
    {
        // Hủy đăng ký sự kiện khi UI này bị hủy
        TreasureManager.OnTreasureChanged -= UpdateCoinText;
    }

    private void UpdateCoinText(int currentCoins)
    {
        if (coinText != null)
        {
            coinText.text = prefix + currentCoins.ToString();
        }
    }
}
