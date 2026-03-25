using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    [Header("Kéo các PREFAB (Khối lập phương) vào đây")]
    public Item[] items;

    [Header("Kéo các FILE DỮ LIỆU (Tờ giấy màu xanh) vào đây")]
    public List<ItemData> itemDataList = new List<ItemData>();

    private Dictionary<string, Item> collectableItemsDict = new Dictionary<string, Item>();
    private Dictionary<string, ItemData> itemDataDict = new Dictionary<string, ItemData>();

    private void Awake()
    {
        // Khởi tạo từ điển cho Prefabs
        foreach (Item collectable in items)
        {
            if (collectable != null)
            {
                // Kiểm tra xem Prefab đã được gắn Data (file xanh) chưa
                if (collectable.data != null)
                {
                    // DÙNG .Trim() ĐỂ CHÉM BAY MỌI DẤU CÁCH THỪA TỪ INSPECTOR
                    string itemName = collectable.data.itemName.Trim();

                    if (!collectableItemsDict.ContainsKey(itemName))
                    {
                        collectableItemsDict.Add(itemName, collectable);
                        Debug.Log(">> 📦 ĐÃ NẠP PREFAB VÀO KHO: [" + itemName + "]");
                    }
                }
                else
                {
                    Debug.LogError(">> 🔴 LỖI: Prefab [" + collectable.gameObject.name + "] chưa được kéo file ItemData vào ô 'Data'!");
                }
            }
        }

        // Khởi tạo từ điển cho ItemData
        foreach (ItemData data in itemDataList)
        {
            if (data != null)
            {
                string dataName = data.itemName.Trim();
                if (!itemDataDict.ContainsKey(dataName))
                {
                    itemDataDict.Add(dataName, data);
                }
            }
        }

        // Báo cáo tổng số lượng đồ đã nạp
        Debug.Log(">> 📊 TỔNG KẾT KHO: Đã nạp thành công " + collectableItemsDict.Count + " loại Prefab.");
    }

    // Hàm lấy PREFAB để ném ra map (Dùng cho SeedSpawner)
    public Item GetItemByName(string key)
    {
        if (string.IsNullOrEmpty(key)) return null;

        // Tự động xóa dấu cách cho cả chữ mà Spawner gửi tới tìm
        string cleanKey = key.Trim();

        if (collectableItemsDict.ContainsKey(cleanKey))
        {
            return collectableItemsDict[cleanKey];
        }

        Debug.LogWarning(">> 🟡 CẢNH BÁO: Không tìm thấy Prefab nào có tên là [" + cleanKey + "] trong kho!");
        return null;
    }

    // Hàm lấy DỮ LIỆU để nhét vào túi (Dùng cho Inventory)
    public ItemData GetItemDataByName(string key)
    {
        if (string.IsNullOrEmpty(key)) return null;

        string cleanKey = key.Trim();
        if (itemDataDict.ContainsKey(cleanKey)) return itemDataDict[cleanKey];
        return null;
    }
}