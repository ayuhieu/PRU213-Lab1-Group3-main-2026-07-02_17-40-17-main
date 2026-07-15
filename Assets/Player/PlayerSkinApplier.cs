using UnityEngine;

/// <summary>
/// PlayerSkinApplier — Áp dụng skin đang trang bị lên Player khi vào scene gameplay.
/// Gắn script này vào prefab Player.
/// </summary>
public class PlayerSkinApplier : MonoBehaviour
{
    [Header("Fallback (khi chơi thẳng scene game, không qua Main Menu)")]
    [Tooltip("Danh sách skin dự phòng — cấu hình giống SkinManager nếu cần test trực tiếp")]
    public SkinData[] fallbackSkins;

    [Tooltip("Animator Controller mặc định khi dùng fallback")]
    public RuntimeAnimatorController defaultAnimatorController;

    private void Start()
    {
        if (SkinManager.Instance != null)
        {
            SkinManager.Instance.ApplyToPlayer(gameObject);
            return;
        }

        ApplyFromFallback();
    }

    private void ApplyFromFallback()
    {
        if (fallbackSkins == null || fallbackSkins.Length == 0) return;

        string currentName = PlayerPrefs.GetString("CURRENT_SKIN", "");
        SkinData equipped = null;

        foreach (var skin in fallbackSkins)
        {
            if (skin.skinName == currentName)
            {
                equipped = skin;
                break;
            }
        }

        if (equipped == null)
        {
            foreach (var skin in fallbackSkins)
            {
                if (skin.price == 0)
                {
                    equipped = skin;
                    break;
                }
            }
        }

        if (equipped == null) return;

        var spriteRenderer = GetComponent<SpriteRenderer>();
        var animator = GetComponent<Animator>();
        if (spriteRenderer == null) return;

        spriteRenderer.color = equipped.tintColor;

        if (equipped.useStaticSprite && equipped.skinSprite != null)
        {
            if (animator != null)
                animator.enabled = false;

            spriteRenderer.sprite = equipped.skinSprite;
            return;
        }

        if (animator != null)
        {
            animator.enabled = true;
            animator.runtimeAnimatorController = equipped.animatorController != null
                ? equipped.animatorController
                : defaultAnimatorController;
        }
    }
}
