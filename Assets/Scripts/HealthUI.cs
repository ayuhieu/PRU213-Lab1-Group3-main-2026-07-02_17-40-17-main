using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HealthUI — Hiển thị số mạng sống dạng icon trái tim + số đếm.
/// Lắng nghe event OnHealthChanged từ PlayerHealth để tự cập nhật.
/// </summary>
public class HealthUI : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Text hiển thị số mạng sống — kéo TMP_Text object vào đây")]
    public TMP_Text heartCountText;

    [Header("Display Settings")]
    [Tooltip("Icon trái tim hiển thị trước số. Có thể dùng emoji hoặc ký tự")]
    public string heartIcon = "❤";

    // Chống phát nhạc Lose nhiều lần khi máu đã về 0
    private bool hasPlayedLoseSound = false;

    private void OnEnable()
    {
        // Đăng ký lắng nghe event khi component được bật
        PlayerHealth.OnHealthChanged += UpdateHealthUI;
    }

    private void OnDisable()
    {
        // Hủy đăng ký khi component bị tắt — tránh memory leak
        PlayerHealth.OnHealthChanged -= UpdateHealthUI;
    }

    /// <summary>
    /// Được gọi tự động mỗi khi máu player thay đổi.
    /// </summary>
    /// <param name="currentHealth">Máu hiện tại</param>
    /// <param name="maxHealth">Máu tối đa</param>
    private void UpdateHealthUI(int currentHealth, int maxHealth)
    {
        // Phát nhạc Lose khi máu về 0
        // Đặt phần này lên trước để dù Text UI chưa kéo vào thì nhạc Lose vẫn chạy
        if (currentHealth <= 0 && !hasPlayedLoseSound)
        {
            hasPlayedLoseSound = true;

            if (AudioManager.instance != null)
            {
                Debug.Log("Đã gọi nhạc Lose");
                AudioManager.instance.PlayLoseMusic();
            }
            else
            {
                Debug.LogWarning("Không tìm thấy AudioManager để phát nhạc Lose!");
            }
        }

        // Nếu máu được hồi lại > 0 thì cho phép phát Lose lại ở lần thua sau
        if (currentHealth > 0)
        {
            hasPlayedLoseSound = false;
        }

        // Cập nhật UI máu
        if (heartCountText == null)
        {
            Debug.LogWarning("HealthUI chưa được gắn heartCountText trong Inspector!");
            return;
        }

        // Hiển thị: ❤ 2
        heartCountText.text = heartIcon + " " + currentHealth;
    }
}