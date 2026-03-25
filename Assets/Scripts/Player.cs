using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public InventoryManager inventoryManager;
    private TileManager tileManager;

    private void Start()
    {
        tileManager = GameManager.instance.tileManager;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            HandleInteraction();
        }
    }

    private void HandleInteraction()
    {
        if (tileManager == null) return;

        Vector3Int position = tileManager.interactableMap.WorldToCell(transform.position);
        string tileName = tileManager.GetTileName(position);
        string tileState = tileManager.GetTileState(position);

        // --- CHUYỂN LOGIC THU HOẠCH LÊN TRÊN CÙNG ---
        // (Vì thu hoạch có thể dùng tay không, không cần check Toolbar)
        if (tileState.StartsWith("grown_"))
        {
            string cropName = tileState.Replace("grown_", "");
            CropData crop = LevelManager.instance.allCrops.Find(c => c.cropName == cropName);

            if (crop != null)
            {
                Item harvestedItem = GameManager.instance.itemManager.GetItemByName(crop.yieldItem.itemName);

                if (harvestedItem != null)
                {
                    inventoryManager.Add("backpack", harvestedItem);
                    tileManager.Harvest(position);
                    LevelManager.instance.AddHarvestXP();
                    Debug.Log("Đã thu hoạch: " + harvestedItem.data.itemName);
                }
                else
                {
                    Debug.LogWarning("CẢNH BÁO: Chưa kéo Prefab của " + crop.yieldItem.itemName + " vào Item Manager!");
                }
            }
            return; // Thu hoạch xong thì dừng, không cuốc/trồng nữa
        }

        // --- BẮT ĐẦU KIỂM TRA TOOLBAR ĐỂ CUỐC/TRỒNG ---
        var selectedSlot = inventoryManager.toolbar.selectedSlot;
        if (selectedSlot == null || string.IsNullOrEmpty(selectedSlot.itemName)) return; // Không cầm gì thì dừng

        string selectedItemName = selectedSlot.itemName;

        // 1. CUỐC ĐẤT
        if (tileName == "interactable" && tileState == "" && selectedItemName == "Hoe")
        {
            tileManager.PlowTile(position);
            return;
        }

        // 2. TRỒNG CÂY
        if (tileState == "plowed")
        {
            Debug.Log(">> Đang đứng trên đất đã cuốc. Đang cầm vật phẩm tên là: [" + selectedItemName + "]");

            CropData crop = LevelManager.instance.GetCropBySeed(selectedItemName);

            if (crop != null)
            {
                Debug.Log(">> Đã tìm thấy dữ liệu cây trồng: " + crop.cropName);
                if (LevelManager.instance.currentLevel >= crop.unlockLevel)
                {
                    Debug.Log(">> Đủ level! Bắt đầu trồng cây...");
                    tileManager.PlantSeed(position, crop);

                    // --- SỬA Ở ĐÂY NÈ BRO ---
                    selectedSlot.RemoveItem(); // Trừ hạt giống trong dữ liệu
                    GameManager.instance.uiManager.RefreshAll(); // Gọi UI cập nhật lại giao diện ngay lập tức
                    // ------------------------
                }
                else
                {
                    Debug.LogWarning(">> Bị chặn: Level hiện tại chưa đủ để trồng cây này!");
                }
            }
            else
            {
                Debug.LogError(">> LỖI: Không tìm thấy CropData nào khớp với hạt giống mang tên [" + selectedItemName + "]. Hãy kiểm tra lại file LevelManager!");
            }
            return;
        }
    }

    public void DropItem(Item item)
    {
        if (item == null) return;
        Vector2 spawnLocation = transform.position;
        Vector2 spawnOffset = Random.insideUnitCircle * 1.5f;
        Item droppedItem = Instantiate(item, spawnLocation + spawnOffset, Quaternion.identity);
        if (droppedItem.rb2d != null) droppedItem.rb2d.AddForce(spawnOffset * 0.5f, ForceMode2D.Impulse);
    }

    public void DropItem(Item item, int numToDrop)
    {
        for (int i = 0; i < numToDrop; i++) { DropItem(item); }
    }
}