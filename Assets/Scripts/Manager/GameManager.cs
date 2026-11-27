using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Tilemaps;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Lưu thứ tự màn chơi được chọn từ màn hình Map (Màn 1 ứng với vị trí 0)
    public static int SelectedLevelIndex = 0;

    [Header("Danh sách Màn chơi (Kéo LevelData_01, 02... vào đây)")]
    [SerializeField] private List<LevelData> allLevels = new List<LevelData>();
    private GameObject currentMapInstance;

    [Header("Giao diện UI (Kéo thả Text & Panel vào đây)")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;

    public bool IsGameOver { get; private set; }

    // Lấy dữ liệu của màn chơi hiện tại
    public LevelData CurrentLevelData => (allLevels != null && allLevels.Count > 0 && SelectedLevelIndex < allLevels.Count)
        ? allLevels[SelectedLevelIndex]
        : null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        // Lắng nghe sự kiện từ EconomyManager và PlayerBase
        EconomyManager.OnGoldChanged += UpdateGoldUI;
        PlayerBase.OnBaseHealthChanged += HandleBaseLivesChanged;
        PlayerBase.OnBaseDestroyed += TriggerGameOver;
    }

    private void OnDisable()
    {
        EconomyManager.OnGoldChanged -= UpdateGoldUI;
        PlayerBase.OnBaseHealthChanged -= HandleBaseLivesChanged;
        PlayerBase.OnBaseDestroyed -= TriggerGameOver;
    }

    private void Start()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        LoadCurrentLevel();

        if (PlayerBase.Instance != null)
        {
            HandleBaseLivesChanged(PlayerBase.Instance.CurrentLives, PlayerBase.Instance.MaxLives);
        }

        if (EconomyManager.Instance != null)
        {
            UpdateGoldUI(EconomyManager.Instance.CurrentGold);
        }
    }

    private void LoadCurrentLevel()
    {
        LevelData data = CurrentLevelData;
        if (data == null) return;

        if (data.mapPrefab != null)
        {
            if (currentMapInstance != null) Destroy(currentMapInstance);
            currentMapInstance = Instantiate(data.mapPrefab);

            // Tự động căn Camera vào đúng tâm và kích thước của bản đồ vừa sinh ra
            FitCameraToMap(currentMapInstance);
        }

        Debug.Log($"[GameManager] Đã tải {data.levelName} (Level {data.levelIndex})");
    }

    // Giữ lại hàm này để nếu có script khác gọi GameManager.Instance.TakeBaseDamage(1) thì vẫn chạy bình thường
    public void TakeBaseDamage(int damage = 1)
    {
        if (IsGameOver) return;

        if (PlayerBase.Instance != null)
        {
            PlayerBase.Instance.TakeDamage(damage);
        }
    }

    private void HandleBaseLivesChanged(int currentLives, int maxLives)
    {
        if (livesText != null)
        {
            livesText.text = $"Máu: {currentLives}/{maxLives}";
        }
    }

    private void UpdateGoldUI(int goldAmount)
    {
        if (goldText != null)
        {
            goldText.text = $"Vàng: {goldAmount}G";
        }
    }

    public void TriggerVictory()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        Debug.Log("🎉 [GameManager] CHIẾN THẮNG MÀN CHƠI!");
        if (victoryPanel != null) victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        Debug.Log("💀 [GameManager] THUA CUỘC!");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Gắn vào nút "Màn Tiếp Theo" trên Victory Panel
    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        if (allLevels != null && allLevels.Count > 0)
        {
            SelectedLevelIndex = (SelectedLevelIndex + 1) % allLevels.Count;
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Gắn vào nút "Về Bản Đồ" trên Victory / GameOver Panel
    public void BackToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }
    

    private void FitCameraToMap(GameObject mapObj)
    {
        Camera cam = Camera.main;
        if (cam == null || mapObj == null) return;

        Tilemap tilemap = mapObj.GetComponentInChildren<Tilemap>();
        if (tilemap == null) return;

        // Cắt bỏ các ô lưới trống thừa xung quanh để lấy đúng khung hình chữ nhật của thảm cỏ
        tilemap.CompressBounds();
        Bounds mapBounds = tilemap.localBounds;
        Vector3 mapCenter = tilemap.transform.TransformPoint(mapBounds.center);

        // 1. Đưa Camera về đúng chính giữa bản đồ (giữ nguyên Z = -10)
        cam.transform.position = new Vector3(mapCenter.x, mapCenter.y, -10f);

        // 2. Tự động tính Size của Camera để vừa khít chiều dọc và chiều ngang (tỷ lệ 1920x1080)
        float mapWidth = mapBounds.size.x * tilemap.transform.lossyScale.x;
        float mapHeight = mapBounds.size.y * tilemap.transform.lossyScale.y;

        float screenAspect = (float)Screen.width / Screen.height;
        float sizeByHeight = mapHeight / 2f;
        float sizeByWidth = (mapWidth / screenAspect) / 2f;

        // Lấy Math.Min nếu muốn lấp đầy màn hình không hở viền xanh, hoặc Math.Max nếu muốn thấy trọn vẹn 100% mép cỏ
        cam.orthographicSize = Mathf.Min(sizeByHeight, sizeByWidth);
    }
}