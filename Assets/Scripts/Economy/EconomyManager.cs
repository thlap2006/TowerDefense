using System;
using System.Collections.Generic;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    // Singleton giúp các hệ thống khác (TowerBuilder, LevelManager, UI) truy cập nhanh
    public static EconomyManager Instance { get; private set; }

    [Header("Configuration")]
    [Tooltip("File cấu hình thông số kinh tế (ScriptableObject)")]
    [SerializeField] private EconomyConfig config;

    [Tooltip("Số vàng hiện tại của người chơi trong màn chơi")]
    [SerializeField] private int currentGold;

    [Tooltip("Chu kỳ tự động quét tìm EnemyHealth mới sinh ra trong Scene (giây)")]
    [SerializeField] private float enemyScanInterval = 0.2f;

    // Thuộc tính chỉ đọc (Read-only) để bên ngoài kiểm tra số dư vàng hiện tại
    public int CurrentGold => currentGold;

    // Sự kiện phát đi tổng số vàng mới mỗi khi có thay đổi (Dùng cho UI cập nhật Text)
    public static event Action<int> OnGoldChanged;

    // Sự kiện phát đi chi tiết giao dịch: (Số dư mới, Lượng vàng vừa cộng/trừ)
    public static event Action<int, int> OnGoldTransaction;

    // Sự kiện phát đi khi người chơi bấm xây tháp nhưng không đủ vàng: (Vàng hiện có, Giá tháp yêu cầu)
    public static event Action<int, int> OnInsufficientGold;

    private float _scanTimer;

    /// <summary>
    /// Khởi tạo Singleton ngay khi đối tượng được nạp vào Scene.
    /// Đảm bảo chỉ có duy nhất 1 EconomyManager tồn tại.
    /// </summary>
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    /// <summary>
    /// Thiết lập số vàng khởi đầu khi bắt đầu game.
    /// Ưu tiên lấy từ EconomyConfig nếu currentGold chưa được thiết lập sẵn trên Inspector.
    /// </summary>
    private void Start()
    {
        if (currentGold <= 0)
        {
            int startGold = config != null ? config.defaultStartingGold : 150;
            InitializeGold(startGold);
        }
        else
        {
            NotifyGoldChanged(0);
        }

        // Quét và gắn bộ theo dõi cho các Enemy có sẵn trong Scene ngay lúc bắt đầu
        ScanAndAttachEnemyTrackers();
    }

    /// <summary>
    /// Định kỳ quét các đối tượng EnemyHealth mới được Spawner sinh ra để gắn bộ theo dõi nhận vàng.
    /// Giải pháp này giúp bắt sự kiện quái chết từ EnemyHealth mà không cần sửa code của EnemyHealth.cs.
    /// </summary>
    private void Update()
    {
        _scanTimer -= Time.deltaTime;
        if (_scanTimer <= 0f)
        {
            _scanTimer = enemyScanInterval;
            ScanAndAttachEnemyTrackers();
        }
    }

    /// <summary>
    /// Tìm tất cả EnemyHealth đang hoạt động trong Scene và tự động gắn component EnemyGoldTracker nếu chưa có.
    /// </summary>
    private void ScanAndAttachEnemyTrackers()
    {
        EnemyHealth[] activeEnemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        for (int i = 0; i < activeEnemies.Length; i++)
        {
            EnemyHealth enemyHealth = activeEnemies[i];
            if (enemyHealth != null && enemyHealth.GetComponent<EnemyGoldTracker>() == null)
            {
                enemyHealth.gameObject.AddComponent<EnemyGoldTracker>();
            }
        }
    }

    /// <summary>
    /// Khởi tạo hoặc đặt lại số vàng ban đầu (Gọi khi bắt đầu màn chơi hoặc truyền từ LevelData).
    /// </summary>
    public void InitializeGold(int startingGold)
    {
        currentGold = Mathf.Max(0, startingGold);
        NotifyGoldChanged(0);
        Debug.Log($"[Economy] Khởi tạo vàng ban đầu: {currentGold}G");
    }

    /// <summary>
    /// Cộng thêm một lượng vàng dương vào quỹ của người chơi và thông báo cho UI.
    /// </summary>
    public void AddGold(int amount)
    {
        if (amount <= 0) return;

        currentGold += amount;
        NotifyGoldChanged(amount);
        Debug.Log($"[Economy] +{amount}G. Số dư hiện tại: {currentGold}G");
    }

    /// <summary>
    /// Kiểm tra điều kiện xem người chơi có đủ vàng để chi trả một mức phí (cost) hay không.
    /// </summary>
    public bool CanAfford(int cost)
    {
        return cost >= 0 && currentGold >= cost;
    }

    /// <summary>
    /// Thực hiện trừ vàng khi mua/nâng cấp Tower.
    /// Trả về true nếu giao dịch thành công, trả về false và phát sự kiện cảnh báo nếu thiếu vàng.
    /// </summary>
    public bool SpendGold(int cost)
    {
        if (!CanAfford(cost))
        {
            OnInsufficientGold?.Invoke(currentGold, cost);
            Debug.LogWarning($"[Economy] Không đủ vàng! Cần: {cost}G, Hiện có: {currentGold}G");
            return false;
        }

        currentGold -= cost;
        NotifyGoldChanged(-cost);
        Debug.Log($"[Economy] -{cost}G (Xây Tower). Số dư còn lại: {currentGold}G");
        return true;
    }

    /// <summary>
    /// Hàm dự phòng tương đương với SpendGold để đảm bảo tính tương thích với các script gọi tên TrySpendGold.
    /// </summary>
    public bool TrySpendGold(int cost)
    {
        return SpendGold(cost);
    }

    /// <summary>
    /// Tra cứu chi phí xây dựng của từng loại Tower Prefab dựa trên cấu hình trong EconomyConfig.
    /// Hỗ trợ trực tiếp cho TowerBuilder.BuildTower(GameObject towerPrefab).
    /// </summary>
    public int GetTowerCost(GameObject towerPrefab)
    {
        if (towerPrefab == null) return 0;

        if (towerPrefab.GetComponent<ArcherTower>() != null)
            return config != null ? config.archerTowerCost : 100;

        if (towerPrefab.GetComponent<WizardTower>() != null)
            return config != null ? config.wizardTowerCost : 125;

        if (towerPrefab.GetComponent<LightningTower>() != null)
            return config != null ? config.lightningTowerCost : 150;

        if (towerPrefab.GetComponent<CanonTower>() != null)
            return config != null ? config.canonTowerCost : 175;

        return config != null ? config.defaultTowerCost : 100;
    }

    /// <summary>
    /// Xử lý tính toán và cộng vàng thưởng ngay khi nhận thông báo một EnemyHealth bị tiêu diệt bởi sát thương.
    /// </summary>
    public void HandleEnemyKilled(EnemyHealth killedEnemy)
    {
        if (killedEnemy == null) return;

        int reward = config != null
            ? config.CalculateRewardForEnemy(killedEnemy)
            : 10;

        AddGold(reward);
    }

    /// <summary>
    /// Phát tín hiệu (Event) để các hệ thống lắng nghe (như UI) cập nhật ngay lập tức mà không cần tham chiếu trực tiếp.
    /// </summary>
    private void NotifyGoldChanged(int delta)
    {
        OnGoldChanged?.Invoke(currentGold);
        if (delta != 0)
        {
            OnGoldTransaction?.Invoke(currentGold, delta);
        }
    }
}

/// <summary>
/// Component phụ trợ tự động gắn vào các đối tượng có EnemyHealth trong lúc chạy game.
/// Giúp phát hiện chính xác thời điểm hàm Die() của EnemyHealth gọi gameObject.SetActive(false)
/// mà hoàn toàn KHÔNG cần chỉnh sửa file EnemyHealth.cs hay EnemyMovement.cs.
/// </summary>
[DisallowMultipleComponent]
public class EnemyGoldTracker : MonoBehaviour
{
    private EnemyHealth _enemyHealth;
    private bool _hasRewardedThisLife;

    /// <summary>
    /// Lấy tham chiếu đến EnemyHealth trên cùng GameObject khi vừa được gắn vào.
    /// </summary>
    private void Awake()
    {
        _enemyHealth = GetComponent<EnemyHealth>();
    }

    /// <summary>
    /// Mỗi khi quái vật được kích hoạt lại (hỗ trợ cả Instantiate lẫn Object Pooling),
    /// đặt lại cờ trạng thái nhận thưởng về false.
    /// </summary>
    private void OnEnable()
    {
        _hasRewardedThisLife = false;
    }

    /// <summary>
    /// Tự động được Unity gọi ngay khi EnemyHealth.Die() chạy lệnh gameObject.SetActive(false)
    /// hoặc khi EnemyMovement.ReachEndPoint() chạy lệnh Destroy(gameObject).
    /// </summary>
    private void OnDisable()
    {
        // Bỏ qua nếu Scene đang đóng/chuyển cảnh hoặc chưa có EconomyManager
        if (!gameObject.scene.isLoaded || EconomyManager.Instance == null)
            return;

        if (_enemyHealth == null || _hasRewardedThisLife)
            return;

        // PHÂN BIỆT CHÍNH XÁC:
        // - Nếu quái chết do bị bắn hạ (EnemyHealth.Die): CurrentHealth sẽ bằng 0 (<= 0) -> Cộng vàng!
        // - Nếu quái lọt vào nhà chính (EnemyMovement.ReachEndPoint): CurrentHealth vẫn > 0 -> Không cộng vàng!
        if (_enemyHealth.CurrentHealth <= 0)
        {
            _hasRewardedThisLife = true;
            EconomyManager.Instance.HandleEnemyKilled(_enemyHealth);
        }
    }
}