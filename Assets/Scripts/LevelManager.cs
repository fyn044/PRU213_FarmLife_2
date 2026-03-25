using UnityEngine;
using UnityEngine.UI;
using System.Collections; // Cần thêm cái này để dùng Coroutine đếm thời gian
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Level Stats")]
    public int currentLevel = 1;
    public int cropsHarvested = 0;
    public int cropsPerLevel = 5;

    [Header("UI Elements")]
    public Text levelText;
    public Slider xpSlider;

    // --- MỚI THÊM: Biến chứa cái chữ Level Up ---
    public GameObject levelUpNotification;

    [Header("Crop Settings")]
    public List<CropData> allCrops;

    public Transform dropPosition;

    private void Awake() { instance = this; }

    private void Start()
    {
        if (xpSlider != null) xpSlider.maxValue = cropsPerLevel;

        // Đảm bảo lúc mới vào game thì cái dòng chữ tắt đi
        if (levelUpNotification != null) levelUpNotification.SetActive(false);

        UpdateUI();
    }

    public void AddHarvestXP()
    {
        cropsHarvested++;

        if (cropsHarvested >= cropsPerLevel)
        {
            LevelUp();
        }
        UpdateUI();
    }

    private void LevelUp()
    {
        currentLevel++;
        cropsHarvested = 0;

        // Mở khóa hạt giống mới và cho nó rơi ra bản đồ
        UnlockNewSeeds();

        Debug.Log(">> Lên cấp! Đã mở khóa hạt giống mới.");

        // --- MỚI THÊM: Bật chữ Level Up và gọi hàm đếm 3 giây ---
        if (levelUpNotification != null)
        {
            levelUpNotification.SetActive(true);
            StartCoroutine(HideLevelUpText()); // Gọi bộ đếm thời gian
        }
    }

    // --- MỚI THÊM: Bộ đếm thời gian tắt chữ ---
    private IEnumerator HideLevelUpText()
    {
        // Chờ đúng 3 giây (ông có thể đổi số 3f thành số khác nếu muốn)
        yield return new WaitForSeconds(3f);

        // Sau 3 giây thì tắt đi
        if (levelUpNotification != null)
        {
            levelUpNotification.SetActive(false);
        }
    }

    private void UnlockNewSeeds()
    {
        foreach (CropData crop in allCrops)
        {
            if (crop.unlockLevel == currentLevel)
            {
                Item seedItem = GameManager.instance.itemManager.GetItemByName(crop.seedItemName);
                if (seedItem != null)
                {
                    GameManager.instance.player.DropItem(seedItem, 3);
                }
            }
        }
    }

    public void UpdateUI()
    {
        if (levelText != null) levelText.text = "LEVEL: " + currentLevel;

        if (xpSlider != null)
        {
            xpSlider.value = cropsHarvested;
            xpSlider.maxValue = cropsPerLevel;
        }
    }

    public CropData GetCropBySeed(string seedName)
    {
        if (allCrops == null || allCrops.Count == 0)
        {
            Debug.LogError(">> LỖI DỮ LIỆU: Danh sách 'All Crops' trong LevelManager đang bị TRỐNG!");
            return null;
        }

        string cleanSeedName = seedName.Trim();

        foreach (CropData crop in allCrops)
        {
            if (crop == null) continue;

            string cleanCropSeedName = crop.seedItemName.Trim();

            if (cleanCropSeedName == cleanSeedName)
            {
                return crop;
            }
        }

        Debug.LogError(">> LỖI TÌM KIẾM: Không có cây nào chứa Seed Item Name là [" + cleanSeedName + "]");
        return null;
    }
}