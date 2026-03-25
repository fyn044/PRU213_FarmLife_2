using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileManager : MonoBehaviour
{
    public Tilemap interactableMap;
    public Tile hiddenInteractableTile;
    public Tile plowedTile;

    // Cuốn sổ ghi chép trạng thái ô đất. 
    // Key: Tọa độ, Value: Trạng thái (ví dụ: "plowed", "seeded_Carrot", "grown_Carrot")
    public Dictionary<Vector3Int, string> tileStates = new Dictionary<Vector3Int, string>();

    void Start()
    {
        foreach (var position in interactableMap.cellBounds.allPositionsWithin)
        {
            TileBase tile = interactableMap.GetTile(position);

            if (tile != null && tile.name == "interactable_visible")
            {
                interactableMap.SetTile(position, hiddenInteractableTile);
            }
        }
    }

    public string GetTileName(Vector3Int position)
    {
        if (interactableMap != null)
        {
            TileBase tile = interactableMap.GetTile(position);
            if (tile != null) return tile.name;
        }
        return "";
    }

    public string GetTileState(Vector3Int position)
    {
        if (tileStates.ContainsKey(position)) return tileStates[position];
        return "";
    }

    // 1. Hành động Cuốc đất (Giữ nguyên)
    public void PlowTile(Vector3Int position)
    {
        interactableMap.SetTile(position, plowedTile);
        tileStates[position] = "plowed";
    }

    // 2. Hành động Trồng cây: Nhận thêm tham số CropData
    public void PlantSeed(Vector3Int position, CropData crop)
    {
        // Thay đổi hình ảnh ô đất sang loại hạt giống tương ứng (ép kiểu Sprite sang Tile)
        // Lưu ý: Các Sprite trong CropData phải được cài đặt là Tile Asset nếu bạn dùng SetTile trực tiếp như này
        // Hoặc bạn có thể dùng RuleTile/Tile tùy biến.
        
        // Cách đơn giản nhất nếu bạn dùng Tile thông thường:
        Tile seedTile = ScriptableObject.CreateInstance<Tile>();
        seedTile.sprite = crop.seededSprite;

        interactableMap.SetTile(position, seedTile);
        tileStates[position] = "seeded_" + crop.cropName; // Lưu trạng thái kèm tên cây

        StartCoroutine(GrowCrop(position, crop));
    }

    private IEnumerator GrowCrop(Vector3Int position, CropData crop)
    {
        yield return new WaitForSeconds(crop.growthTime);

        // Kiểm tra xem tại vị trí đó người chơi có phá đất hay trồng đè gì không trước khi cho lớn
        if (tileStates.ContainsKey(position) && tileStates[position] == "seeded_" + crop.cropName)
        {
            Tile grownTile = ScriptableObject.CreateInstance<Tile>();
            grownTile.sprite = crop.grownSprite;

            interactableMap.SetTile(position, grownTile);
            tileStates[position] = "grown_" + crop.cropName; // Đánh dấu cây đã lớn
        }
    }

    // 3. Hành động Thu hoạch
    public void Harvest(Vector3Int position)
    {
        // Thu hoạch xong trả về đất đã cuốc (plowed) để trồng tiếp
        interactableMap.SetTile(position, plowedTile);
        tileStates[position] = "plowed";
    }
}