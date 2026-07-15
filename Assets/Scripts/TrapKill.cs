using UnityEngine;

/// <summary>
/// TrapKill — Bẫy gây chết ngay lập tức khi Player chạm vào.
/// 
/// Cách dùng:
///   - Gắn script này vào GameObject bẫy (Fire_1, Spike, v.v.)
///   - Đảm bảo GameObject có Collider2D và bật "Is Trigger"
///   - Player phải có tag "Player" và component PlayerHealth
/// </summary>
public class TrapKill : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ xử lý khi chạm vào Player
        if (!other.CompareTag("Player")) return;

        // Lấy component PlayerHealth từ Player
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            Debug.Log("[TrapKill] Player chạm bẫy! Chết ngay lập tức.");

            // Gây sát thương bằng đúng maxHealth → máu về 0 → Die() được gọi
            playerHealth.TakeDamage(playerHealth.MaxHealth);
        }
        else
        {
            Debug.LogWarning("[TrapKill] Không tìm thấy PlayerHealth trên Player!");
        }
    }
}
