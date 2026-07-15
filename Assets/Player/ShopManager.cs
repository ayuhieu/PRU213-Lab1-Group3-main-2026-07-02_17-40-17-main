using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// ShopManager — Quản lý giao diện cửa hàng skin.
/// Dữ liệu skin và lưu trữ được xử lý bởi SkinManager.
/// </summary>
public class ShopManager : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("Transform của GameObject 'Content' bên trong Scroll View")]
    public Transform contentParent;

    [Tooltip("Prefab mẫu của một ô skin UI (phải có component SkinShopItemUI)")]
    public GameObject skinItemPrefab;

    [Tooltip("TextMeshPro hiển thị số tiền vàng hiện tại")]
    public TextMeshProUGUI treasureText;

    private readonly List<SkinShopItemUI> spawnedItems = new List<SkinShopItemUI>();

    private SkinManager SkinMgr => SkinManager.Instance;

    private void Start()
    {
        if (SkinMgr != null)
            SkinMgr.LoadSkinData();

        GenerateShopItems();
        UpdateTreasureText();
    }

    private void Update()
    {
        UpdateTreasureText();
    }

    public int GetTreasure()
    {
        if (TreasureManager.Instance == null) return 0;
        return TreasureManager.Instance.Treasure;
    }

    public bool CanBuy(int price)
    {
        if (TreasureManager.Instance == null) return false;
        return TreasureManager.Instance.CanSpend(price);
    }

    public bool SpendTreasure(int price)
    {
        if (TreasureManager.Instance == null) return false;
        return TreasureManager.Instance.SpendTreasure(price);
    }

    public void UpdateTreasureText()
    {
        if (treasureText != null)
            treasureText.text = "Treasure: " + GetTreasure();
    }

    public void GenerateShopItems()
    {
        if (SkinMgr == null || SkinMgr.Skins == null || contentParent == null) return;

        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        spawnedItems.Clear();

        foreach (var skin in SkinMgr.Skins)
        {
            GameObject itemObj = Instantiate(skinItemPrefab, contentParent);
            SkinShopItemUI itemUI = itemObj.GetComponent<SkinShopItemUI>();
            itemUI.Setup(skin, this);
            spawnedItems.Add(itemUI);
        }
    }

    public void RefreshAllItems()
    {
        foreach (var item in spawnedItems)
        {
            if (item != null)
                item.RefreshUI();
        }

        UpdateTreasureText();
    }

    public void SaveSkinData()
    {
        if (SkinMgr != null)
            SkinMgr.SaveSkinData();
    }

    public void SetCurrentSkin(string skinName)
    {
        if (SkinMgr != null)
            SkinMgr.SetCurrentSkin(skinName);
    }

    public string GetCurrentSkin()
    {
        if (SkinMgr != null)
            return SkinMgr.GetCurrentSkin();

        return PlayerPrefs.GetString("CURRENT_SKIN", "Classic");
    }
}
