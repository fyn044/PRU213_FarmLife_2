using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public ItemManager itemManager;
    public TileManager tileManager;
    public UI_Manager uiManager;
    public Player player;

    private void Awake()
    {
        // Hệ thống Singleton chuẩn
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return; // Thoát ngay để không chạy các dòng dưới
        }

        instance = this;
        DontDestroyOnLoad(this.gameObject);

        // Tự động lấy các Manager nếu nằm chung 1 Object
        if (itemManager == null) itemManager = GetComponent<ItemManager>();
        if (tileManager == null) tileManager = GetComponent<TileManager>();
        if (uiManager == null) uiManager = GetComponent<UI_Manager>();
    }

    private void Update()
    {
        // Luôn cập nhật Player nếu bị mất (do chuyển Scene)
        if (player == null)
        {
            player = FindObjectOfType<Player>();
        }
    }
}