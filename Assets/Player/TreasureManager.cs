using UnityEngine;
using System;

/// <summary>
/// TreasureManager — Singleton quản lý số tiền vàng (treasure/coin) của người chơi.
/// 
/// Chức năng chính:
///   - Lưu trữ số tiền hiện tại và đồng bộ với PlayerPrefs (bộ nhớ thiết bị)
///   - Cung cấp phương thức cộng tiền (AddTreasure) và trừ tiền (SpendTreasure)
///   - Singleton + DontDestroyOnLoad: đảm bảo dữ liệu tiền không bị mất khi chuyển scene
/// </summary>
public class TreasureManager : MonoBehaviour
{
    // Singleton Instance — cho phép các script khác truy cập qua TreasureManager.Instance
    public static TreasureManager Instance;

    // Sự kiện được gọi mỗi khi số Xu thay đổi
    public static Action<int> OnTreasureChanged;

    [SerializeField]
    [Tooltip("Số tiền vàng hiện tại của người chơi (chỉ đọc trong Inspector khi chơi)")]
    private int treasure = 0;

    /// <summary>Thuộc tính chỉ đọc để lấy số tiền hiện tại từ bên ngoài</summary>
    public int Treasure => treasure;

    // Key dùng để lưu/đọc số tiền từ PlayerPrefs
    private const string TREASURE_KEY = "TREASURE";

    /// <summary>
    /// Awake() chạy trước Start(). Thiết lập Singleton và tải tiền từ bộ nhớ.
    /// DontDestroyOnLoad giúp TreasureManager tồn tại xuyên suốt các scene.
    /// </summary>
    private void Awake()
    {
        // Nếu đã có Instance khác tồn tại rồi → phá hủy bản này để tránh trùng lặp
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Đặt Instance là chính mình
        Instance = this;

        // Giữ GameObject này tồn tại khi chuyển scene
        DontDestroyOnLoad(gameObject);

        // Tải số tiền đã lưu từ bộ nhớ thiết bị
        LoadTreasure();
    }

    /// <summary>
    /// Cộng thêm tiền vàng cho người chơi và lưu ngay vào bộ nhớ.
    /// Được gọi bởi TreasurePickup khi người chơi nhặt coin.
    /// </summary>
    /// <param name="amount">Số tiền cần cộng thêm</param>
    public void AddTreasure(int amount)
    {
        treasure += amount;
        SaveTreasure(); // Lưu ngay sau khi thay đổi
        OnTreasureChanged?.Invoke(treasure); // Cập nhật UI
    }

    /// <summary>
    /// Kiểm tra xem người chơi có đủ tiền để chi tiêu không.
    /// </summary>
    /// <param name="amount">Số tiền cần kiểm tra</param>
    /// <returns>true nếu đủ tiền, false nếu không đủ</returns>
    public bool CanSpend(int amount)
    {
        return treasure >= amount;
    }

    /// <summary>
    /// Trừ tiền vàng của người chơi (dùng khi mua skin).
    /// Chỉ trừ khi đủ tiền. Lưu vào bộ nhớ sau khi trừ thành công.
    /// </summary>
    /// <param name="amount">Số tiền cần trừ</param>
    /// <returns>true nếu trừ thành công, false nếu không đủ tiền</returns>
    public bool SpendTreasure(int amount)
    {
        if (!CanSpend(amount)) return false;

        treasure -= amount;
        SaveTreasure(); // Lưu ngay sau khi thay đổi
        OnTreasureChanged?.Invoke(treasure); // Cập nhật UI
        return true;
    }

    /// <summary>
    /// Ghi số tiền hiện tại vào PlayerPrefs để lưu bền vững.
    /// </summary>
    private void SaveTreasure()
    {
        PlayerPrefs.SetInt(TREASURE_KEY, treasure);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Đọc số tiền đã lưu từ PlayerPrefs.
    /// Nếu chưa có dữ liệu (lần đầu chơi) thì mặc định là 0.
    /// </summary>
    private void LoadTreasure()
    {
        treasure = PlayerPrefs.GetInt(TREASURE_KEY, 0);
        OnTreasureChanged?.Invoke(treasure);
    }
}