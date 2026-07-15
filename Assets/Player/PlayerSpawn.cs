using UnityEngine;

/// <summary>
/// PlayerSpawn — Đặt lại vị trí Player về điểm spawn khi scene bắt đầu.
/// Hữu ích khi chuyển từ scene này sang scene khác và cần reset vị trí Player.
/// </summary>
public class PlayerSpawn : MonoBehaviour
{
    [Tooltip("Điểm spawn — vị trí Player sẽ được teleport đến khi scene bắt đầu")]
    public Transform spawnPoint;

    /// <summary>
    /// Start() chạy một lần khi scene được tải.
    /// Tìm Player trong scene và dịch chuyển về vị trí spawnPoint.
    /// </summary>
    private void Start()
    {
        // Tìm Player trong scene theo Tag "Player"
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null && spawnPoint != null)
        {
            // Reset vận tốc Rigidbody2D để Player không bị trượt sau khi teleport
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;  // Reset vận tốc di chuyển
                rb.angularVelocity = 0f;           // Reset vận tốc xoay
            }

            // Dịch chuyển Player đến điểm spawn
            player.transform.position = spawnPoint.position;
        }
    }
}