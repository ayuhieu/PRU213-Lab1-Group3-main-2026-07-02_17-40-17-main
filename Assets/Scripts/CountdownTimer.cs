using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// CountdownTimer — Đồng hồ đếm ngược cho mỗi màn chơi.
/// 
/// Tính năng:
///   - Đếm ngược từ totalTime (mặc định 40 giây)
///   - Hiển thị thời gian còn lại lên TextMeshPro
///   - Đổi màu cảnh báo: Trắng → Vàng (≤15s) → Đỏ (≤5s)
///   - Hết giờ → load GameOverScene ngay lập tức
///   - Tự dừng khi Player đã chết (tránh load scene 2 lần)
/// 
/// Cách dùng:
///   1. Tạo TextMeshPro UI trong Canvas, gắn script này vào
///   2. Hoặc tạo GameObject riêng, kéo TMP_Text vào field TimerText
/// </summary>
public class CountdownTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [Tooltip("Số giây mỗi màn (mặc định 60)")]
    public float totalTime = 60f;

    [Tooltip("Tên Scene Game Over (phải khớp với Build Settings)")]
    public string gameOverSceneName = "GameOverScene";

    [Header("UI")]
    [Tooltip("TextMeshPro để hiển thị thời gian đếm ngược")]
    public TextMeshProUGUI timerText;

    [Header("Warning Colors")]
    [Tooltip("Màu chữ khi thời gian còn nhiều")]
    public Color normalColor = Color.white;

    [Tooltip("Màu chữ khi còn ≤ 15 giây")]
    public Color warningColor = Color.yellow;

    [Tooltip("Màu chữ khi còn ≤ 5 giây (nguy hiểm)")]
    public Color dangerColor = Color.red;

    // ─────────────────────────────────
    // PRIVATE STATE
    // ─────────────────────────────────
    private float _timeRemaining;
    private bool _isGameOver = false;

    private void Start()
    {
        // RESTORE thời gian từ scene trước nếu có
        // savedTimeRemaining == -1f → game mới → dùng totalTime
        // savedTimeRemaining  > 0  → đang chuyển cảnh cùng màn → tiếp tục đếm
        if (PlayerSpawnData.savedTimeRemaining > 0f)
        {
            _timeRemaining = PlayerSpawnData.savedTimeRemaining;
        }
        else
        {
            _timeRemaining = totalTime;
        }

        UpdateTimerUI();
    }

    /// <summary>
    /// OnDestroy() được gọi ngay trước khi scene bị unload.
    /// Lưu thời gian còn lại vào PlayerSpawnData để scene tiếp theo có thể restore.
    /// </summary>
    private void OnDestroy()
    {
        // Chỉ lưu khi đang còn thời gian (game chưa kết thúc do hết giờ)
        if (!_isGameOver)
        {
            PlayerSpawnData.savedTimeRemaining = _timeRemaining;
        }
    }

    private void Update()
    {
        // Dừng đếm nếu đã game over
        if (_isGameOver) return;

        // Trừ dần thời gian
        _timeRemaining -= Time.deltaTime;

        // Giữ không để xuống âm
        _timeRemaining = Mathf.Max(_timeRemaining, 0f);

        // Cập nhật UI
        UpdateTimerUI();

        // Hết giờ → Game Over
        if (_timeRemaining <= 0f)
        {
            TimeUp();
        }
    }

    /// <summary>
    /// Cập nhật text và màu sắc theo thời gian còn lại.
    /// </summary>
    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        // Hiển thị số giây (làm tròn lên để không hiện 0 khi còn 0.x giây)
        int secondsLeft = Mathf.CeilToInt(_timeRemaining);
        timerText.text = secondsLeft.ToString();

        // Đổi màu cảnh báo theo ngưỡng thời gian
        if (_timeRemaining <= 5f)
            timerText.color = dangerColor;    // Đỏ — nguy hiểm
        else if (_timeRemaining <= 15f)
            timerText.color = warningColor;   // Vàng — cảnh báo
        else
            timerText.color = normalColor;    // Trắng — bình thường
    }

    /// <summary>
    /// Được gọi khi thời gian về 0. Load GameOverScene ngay lập tức.
    /// </summary>
    private void TimeUp()
    {
        if (_isGameOver) return;
        _isGameOver = true;

        Debug.Log("[CountdownTimer] Hết giờ! Game Over.");

        // Reset data spawn để khi chơi lại bắt đầu từ đầu
        PlayerSpawnData.savedHealth = -1;

        // Xóa thời gian đã lưu → khi replay sẽ bắt đầu lại từ totalTime
        PlayerSpawnData.savedTimeRemaining = -1f;

        SceneManager.LoadScene(gameOverSceneName);
    }

    /// <summary>
    /// Dừng đồng hồ từ bên ngoài (ví dụ: khi Player đã chết bởi Enemy/Trap).
    /// Gọi hàm này để tránh đồng hồ load GameOver thêm lần nữa.
    /// </summary>
    public void StopTimer()
    {
        _isGameOver = true;
    }
}
