using UnityEngine;

/// <summary>
/// CameraFollow — Điều khiển Camera đi theo nhân vật (Player).
/// Sử dụng thuật toán nội suy Lerp để camera di chuyển mượt mà hơn.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    [Tooltip("Đối tượng mà camera sẽ đi theo (thường là Player)")]
    public Transform target;

    [Tooltip("Tốc độ bắt kịp/làm mượt di chuyển của camera (giá trị nhỏ = mượt hơn)")]
    public float smoothSpeed = 0.125f;

    [Tooltip("Khoảng cách bù (offset) giữa camera và nhân vật")]
    public Vector3 offset;

    [Header("Zoom Settings")]
    [Tooltip("Size của Camera (2D). Số càng lớn nhìn càng rộng/nhân vật nhỏ lại.")]
    public float targetZoomSize = 8f;

    private Camera _cam;

    void Start()
    {
        _cam = GetComponent<Camera>();
        // Nếu muốn camera tự lấy size hiện tại làm mặc định
        if (_cam != null && _cam.orthographic)
        {
            _cam.orthographicSize = targetZoomSize;
        }
    }
    /// <summary>
    /// LateUpdate chạy sau tất cả các hàm Update khác. 
    /// Đảm bảo camera cập nhật vị trí sau khi nhân vật đã di chuyển xong.
    /// </summary>
    void LateUpdate()
    {
        // Nếu không có đối tượng để theo dõi thì dừng lại
        if (target == null) return;

        // Tính toán vị trí mong muốn của camera (vị trí player + khoảng offset)
        Vector3 desiredPosition = target.position + offset;

        // Nội suy mượt mà từ vị trí hiện tại đến vị trí mong muốn
        Vector3 smoothPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Cập nhật vị trí camera (giữ nguyên trục Z để không làm hỏng hiển thị 2D)
        transform.position = new Vector3(smoothPosition.x, smoothPosition.y, transform.position.z);

        // Cập nhật Zoom (Nếu bạn muốn chỉnh size ngay khi đang chơi game)
        if (_cam != null && _cam.orthographic)
        {
            _cam.orthographicSize = targetZoomSize;
        }
    }
}