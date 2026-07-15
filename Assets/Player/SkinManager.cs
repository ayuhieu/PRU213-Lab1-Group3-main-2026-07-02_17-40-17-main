using UnityEngine;

/// <summary>
/// SkinData — Cấu trúc dữ liệu lưu thông tin của một skin.
/// </summary>
[System.Serializable]
public class SkinData
{
    [Tooltip("Tên định danh duy nhất của skin (dùng để lưu/đọc từ PlayerPrefs)")]
    public string skinName;

    [Tooltip("Sprite (ảnh) đại diện hiển thị trong cửa hàng")]
    public Sprite skinSprite;

    [Tooltip("Giá tiền để mua skin. Đặt = 0 để làm skin mặc định miễn phí")]
    public int price;

    [Tooltip("Trạng thái sở hữu — true nếu người chơi đã mua hoặc skin miễn phí")]
    public bool owned;

    [Tooltip("Animator Controller riêng cho skin này (để trống = dùng controller mặc định)")]
    public RuntimeAnimatorController animatorController;

    [Tooltip("Màu phủ lên nhân vật (dùng để phân biệt skin cùng sprite sheet)")]
    public Color tintColor = Color.white;

    [Tooltip("Bật nếu skin chỉ dùng 1 sprite tĩnh, không dùng animation")]
    public bool useStaticSprite;
}

/// <summary>
/// SkinManager — Singleton quản lý dữ liệu skin xuyên suốt các scene.
/// Lưu trạng thái sở hữu, skin đang trang bị và áp dụng skin lên Player.
/// </summary>
public class SkinManager : MonoBehaviour
{
    public static SkinManager Instance { get; private set; }

    [Header("Skins")]
    [Tooltip("Danh sách tất cả skin trong game")]
    public SkinData[] skins;

    [Header("Player Defaults")]
    [Tooltip("Animator Controller mặc định của Player (Classic)")]
    public RuntimeAnimatorController defaultAnimatorController;

    private const string SKIN_OWNED_PREFIX = "SKIN_OWNED_";
    private const string CURRENT_SKIN_KEY = "CURRENT_SKIN";

    public SkinData[] Skins => skins;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadSkinData();
    }

    public void LoadSkinData()
    {
        if (skins == null) return;

        foreach (var skin in skins)
        {
            if (skin.price == 0)
                skin.owned = true;
            else
                skin.owned = PlayerPrefs.GetInt(SKIN_OWNED_PREFIX + skin.skinName, 0) == 1;
        }
    }

    public void SaveSkinData()
    {
        if (skins == null) return;

        foreach (var skin in skins)
            PlayerPrefs.SetInt(SKIN_OWNED_PREFIX + skin.skinName, skin.owned ? 1 : 0);

        PlayerPrefs.Save();
    }

    public void SetCurrentSkin(string skinName)
    {
        PlayerPrefs.SetString(CURRENT_SKIN_KEY, skinName);
        PlayerPrefs.Save();
    }

    public string GetCurrentSkin()
    {
        string defaultSkin = GetDefaultSkinName();
        return PlayerPrefs.GetString(CURRENT_SKIN_KEY, defaultSkin);
    }

    public SkinData GetSkinByName(string skinName)
    {
        if (skins == null || string.IsNullOrEmpty(skinName)) return null;

        foreach (var skin in skins)
        {
            if (skin.skinName == skinName)
                return skin;
        }

        return null;
    }


    public SkinData GetEquippedSkin()
    {
        return GetSkinByName(GetCurrentSkin());
    }

    public bool IsOwned(string skinName)
    {
        var skin = GetSkinByName(skinName);
        return skin != null && (skin.owned || skin.price == 0);
    }

    public string GetDefaultSkinName()
    {
        if (skins == null) return "";

        foreach (var skin in skins)
        {
            if (skin.price == 0)
                return skin.skinName;
        }

        return skins.Length > 0 ? skins[0].skinName : "";
    }


    /// <summary>
    /// Áp dụng skin đang trang bị lên GameObject Player.
    /// </summary>
    /// 


    public void ApplyToPlayer(GameObject player)
    {
        if (player == null) return;

        var equipped = GetEquippedSkin();
        if (equipped == null)
            equipped = GetSkinByName(GetDefaultSkinName());

        if (equipped == null) return;

        var spriteRenderer = player.GetComponent<SpriteRenderer>();
        var animator = player.GetComponent<Animator>();
        if (spriteRenderer == null) return;

        spriteRenderer.color = equipped.tintColor;

        if (equipped.useStaticSprite && equipped.skinSprite != null)
        {
            if (animator != null)
            {
                animator.runtimeAnimatorController = null;
                animator.enabled = false;
                animator.Rebind();
                animator.Update(0f);
            }

            spriteRenderer.sprite = equipped.skinSprite;
        }
        else
        {
            if (animator != null)
            {
                animator.enabled = true;
                animator.runtimeAnimatorController = equipped.animatorController != null
                    ? equipped.animatorController
                   : defaultAnimatorController;
                   
            }
        }
    }
}
