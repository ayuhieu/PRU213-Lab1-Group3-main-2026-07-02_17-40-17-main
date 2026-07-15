using UnityEngine;

/// <summary>
/// PlayerSpawnData — Lớp static lưu dữ liệu Player truyền giữa các scene.
/// 
/// Vì là static class, dữ liệu tồn tại suốt vòng đời ứng dụng (không bị reset khi load scene).
/// Không cần gắn vào GameObject nào — truy cập trực tiếp qua tên lớp.
/// 
/// Ví dụ sử dụng:
///   PlayerSpawnData.savedHealth = 2;   // Lưu máu trước khi chuyển scene
///   int hp = PlayerSpawnData.savedHealth; // Đọc máu ở scene mới
/// </summary>
public static class PlayerSpawnData
{
    /// <summary>
    /// Vị trí spawn của Player khi chuyển scene.
    /// Hiện tại chưa được sử dụng nhưng sẵn sàng cho tính năng checkpoint.
    /// </summary>
    public static Vector3 spawnPosition;

    /// <summary>
    /// Máu đã lưu khi rời scene trước.
    /// -1  = chưa có dữ liệu (bắt đầu game mới) → PlayerHealth sẽ dùng maxHealth.
    /// > 0 = máu thực tế cần restore khi vào scene mới (giữ nguyên máu sau khi chuyển màn).
    /// </summary>
    public static int savedHealth = -1;

    /// <summary>
    /// Thời gian đếm ngược còn lại khi rời scene trước.
    /// -1f = chưa có dữ liệu (bắt đầu game mới) → CountdownTimer sẽ dùng totalTime.
    /// > 0  = thời gian thực tế cần restore khi vào scene gameplay cùng màn.
    /// </summary>
    public static float savedTimeRemaining = -1f;

    /// <summary>
    /// Reset toàn bộ dữ liệu về trạng thái ban đầu.
    /// Gọi hàm này khi người chơi bắt đầu game mới từ màn hình chính.
    /// </summary>
    public static void Reset()
    {
        spawnPosition = Vector3.zero;
        savedHealth = -1;
        savedTimeRemaining = -1f; // Reset đồng hồ về trạng thái "game mới"
    }
}
