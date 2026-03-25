using UnityEngine;

[CreateAssetMenu(fileName = "New Crop", menuName = "Crops/Crop Data")]
public class CropData : ScriptableObject
{
    public string cropName;         // Tên cây (Ví dụ: Carrot)
    public string seedItemName;     // Tên hạt giống (Ví dụ: Carrot Seed) - PHẢI CÓ DÒNG NÀY
    public ItemData yieldItem;      // Vật phẩm thu hoạch được

    public Sprite seededSprite;
    public Sprite grownSprite;

    public float growthTime = 5f;
    public int unlockLevel = 1;
}