using UnityEngine;

/// <summary>
/// PlayerController — Xử lý input di chuyển và nhảy của Player.
/// 
/// Chức năng:
///   - Di chuyển trái/phải bằng phím A/D hoặc mũi tên trái/phải
///   - Nhảy bằng phím Space, hỗ trợ double-jump (nhảy đôi)
///   - Lật sprite theo hướng di chuyển
///   - Cập nhật animation thông qua Animator parameter "Speed"
///   - Kiểm tra đang đứng trên mặt đất bằng OverlapCircle
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Tốc độ di chuyển ngang của Player (đơn vị/giây)")]
    public float moveSpeed = 5f;

    [Tooltip("Lực nhảy tác dụng lên Rigidbody2D khi Player nhấn nút nhảy")]
    public float jumpForce = 6f;

    [Header("Ground Detection")]
    [Tooltip("Điểm dùng để kiểm tra Player có đang đứng trên mặt đất hay không")]
    public Transform groundCheck;

    [Tooltip("Bán kính vùng kiểm tra tiếp đất (OverlapCircle radius)")]
    public float groundCheckRadius = 0.2f;

    [Tooltip("Layer Mask chỉ định các đối tượng được tính là mặt đất")]
    public LayerMask groundLayer;

    [Tooltip("Số lần nhảy tối đa (1 = nhảy đơn, 2 = double-jump)")]
    public int maxJumps = 2;

    // ── Biến nội bộ ──
    private int _jumpCount = 0;       // Số lần đã nhảy (reset về 1 khi chạm đất)
    private bool _isGrounded;         // Trạng thái đang đứng trên đất
    private Rigidbody2D _rb;          // Component vật lý 2D
    private Animator _anim;           // Component điều khiển animation
    private SpriteRenderer _sr;       // Component hiển thị sprite (dùng để lật nhân vật)

    /// <summary>
    /// Start() chạy một lần khi đối tượng được khởi tạo.
    /// Lấy các component cần thiết từ cùng GameObject.
    /// </summary>
    void Start()
    {
        _rb   = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _sr   = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Update() chạy mỗi frame — xử lý toàn bộ input di chuyển và nhảy.
    /// </summary>
    void Update()
    {
        // ── Di chuyển ngang ──
        float move = 0f;

        // Đọc phím bấm: A / ← = đi trái, D / → = đi phải
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            move = -1f;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            move = 1f;

        // Áp dụng vận tốc ngang, giữ nguyên vận tốc dọc (để trọng lực hoạt động bình thường)
        _rb.linearVelocity = new Vector2(move * moveSpeed, _rb.linearVelocity.y);

        // Lật sprite theo hướng di chuyển (trái = flipX true, phải = flipX false)
        if (move != 0)
            _sr.flipX = move < 0;

        // Cập nhật animation dựa trên tốc độ di chuyển (0 = đứng yên, > 0 = chạy)
        _anim.SetFloat("Speed", Mathf.Abs(move));

        // ── Kiểm tra tiếp đất ──
        // Dùng OverlapCircle để phát hiện va chạm với layer mặt đất
        _isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Khi đang đứng trên đất → reset đếm nhảy về 0 (cho phép nhảy lên)
        // Nếu chạm đất thì reset về 0 lần nhảy
        if (_isGrounded && _rb.linearVelocity.y <= 0.1f)
        {
            _jumpCount = 0;
        }

        // ── Nhảy (hỗ trợ double-jump) ──
        // Điều kiện: bấm Space VÀ chưa dùng hết số lần nhảy cho phép
        if (Input.GetKeyDown(KeyCode.Space) && _jumpCount < maxJumps)
        {
            // Áp dụng lực nhảy theo trục Y, giữ nguyên vận tốc ngang
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
            _jumpCount++;
        }
    }
}