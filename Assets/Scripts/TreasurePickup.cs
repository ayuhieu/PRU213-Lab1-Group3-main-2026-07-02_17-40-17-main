using UnityEngine;

/// <summary>
/// TreasurePickup — Xử lý logic khi Player nhặt được Treasure (Kho báu).
/// 
/// Tính năng:
///   - Phát hiện va chạm với Player (dùng Trigger)
///   - Cộng điểm/kho báu vào TreasureManager
///   - Phát âm thanh khi nhặt kho báu
///   - Nếu là kho báu cuối thì phát nhạc Win
///   - Biến mất (Destroy) sau khi nhặt
/// </summary>
public class TreasurePickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    [Tooltip("Số lượng vàng/kho báu được cộng khi nhặt")]
    public int treasureAmount = 1;

    [Header("Win Settings")]
    [Tooltip("Tick vào nếu item này là kho báu cuối cùng để thắng game")]
    public bool isWinTreasure = false;

    // Cờ chống nhặt 2 lần (khi Player có nhiều Collider2D)
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Kiểm tra xem object chạm vào có phải là Player không
        // Nếu đã được nhặt rồi thì bỏ qua (tránh cộng 2 lần)
        if (collected) return;
        if (other.CompareTag("Player"))
        {
            collected = true; // Đánh dấu đã nhặt ngay lập tức
            // Phát âm thanh khi nhặt Treasure
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlayRewardSound();
            }

            // Cộng vàng/kho báu vào TreasureManager
            if (TreasureManager.Instance != null)
            {
                TreasureManager.Instance.AddTreasure(treasureAmount);
            }
            else
            {
                Debug.LogWarning("[TreasurePickup] Không tìm thấy TreasureManager.Instance!");
            }

            Debug.Log($"[TreasurePickup] Player nhặt được Treasure! Cộng {treasureAmount} vàng.");

            // 4. Nếu đây là kho báu cuối / vật phẩm thắng game thì phát nhạc Win
            if (isWinTreasure)
            {
                if (AudioManager.instance != null)
                {
                    Debug.Log("Đã gọi nhạc Win từ TreasurePickup");
                    AudioManager.instance.PlayWinMusic();
                }
                else
                {
                    Debug.LogWarning("Không tìm thấy AudioManager để phát nhạc Win!");
                }
            }

            // 5. Hủy object Treasure khỏi Scene sau khi đã nhặt
            Destroy(gameObject);
        }
    }
}