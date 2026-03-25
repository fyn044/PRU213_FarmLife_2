using UnityEngine;
using System.Collections.Generic;

public class SeedSpawner : MonoBehaviour
{
    [Header("Cấu hình")]
    public float spawnInterval = 5f;
    public Vector2 spawnArea = new Vector2(10, 10);

    private void Start()
    {
        Debug.Log(">> 🟢 Spawner ĐÃ KHỞI ĐỘNG! Bắt đầu đếm ngược...");
        // Gọi hàm SpawnLogic sau mỗi spawnInterval giây
        InvokeRepeating("SpawnLogic", 2f, spawnInterval);
    }

    void SpawnLogic()
    {
        Debug.Log(">> ⏳ Spawner đang cố gắng rớt hạt...");

        if (LevelManager.instance == null)
        {
            Debug.LogError(">> 🔴 LỖI: Không tìm thấy LevelManager!");
            return;
        }

        // Lấy danh sách hạt đã mở khóa
        List<CropData> possibleCrops = new List<CropData>();
        foreach (var crop in LevelManager.instance.allCrops)
        {
            if (LevelManager.instance.currentLevel >= crop.unlockLevel)
            {
                possibleCrops.Add(crop);
            }
        }

        if (possibleCrops.Count > 0)
        {
            // Bốc thăm ngẫu nhiên
            CropData randomCrop = possibleCrops[Random.Range(0, possibleCrops.Count)];
            Debug.Log(">> 🎲 Chọn ngẫu nhiên cây: " + randomCrop.cropName + ". Đang tìm Prefab tên là: [" + randomCrop.seedItemName + "]");

            Item seedPrefab = GameManager.instance.itemManager.GetItemByName(randomCrop.seedItemName);

            if (seedPrefab != null)
            {
                Vector3 pos = new Vector3(
                    Random.Range(-spawnArea.x, spawnArea.x),
                    Random.Range(-spawnArea.y, spawnArea.y),
                    0
                ) + transform.position;

                // Ép trục Z = 0 để hạt giống không bị rơi ra sau lưng Camera
                pos.z = 0;

                Instantiate(seedPrefab, pos, Quaternion.identity);
                Debug.Log(">> ✅ THÀNH CÔNG! Đã rớt hạt: " + seedPrefab.name + " tại vị trí " + pos);
            }
            else
            {
                Debug.LogError(">> 🔴 LỖI: Không tìm thấy Prefab cho hạt giống [" + randomCrop.seedItemName + "] trong ItemManager! Hãy kiểm tra lại danh sách Items.");
            }
        }
        else
        {
            Debug.LogWarning(">> 🟡 Không có hạt giống nào đủ điều kiện Level để rớt.");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(spawnArea.x * 2, spawnArea.y * 2, 0));
    }
}