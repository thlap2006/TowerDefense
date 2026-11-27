using System;
using System.Collections;
using UnityEngine;

public class PlayerBase : MonoBehaviour
{
    public static PlayerBase Instance { get; private set; }

    [Header("Base Lives Settings (Cơ chế số mạng)")]
    [SerializeField] private int maxLives = 10;
    [SerializeField] private int _currentLives;
    [SerializeField] private int livesLostPerEnemy = 1; // Mỗi quái lọt qua trừ 1 mạng

    [Header("Path Fallback (Tự động kiểm tra điểm cuối đường đi)")]
    [SerializeField] private Path levelPath;
    [SerializeField] private float baseReachCheckRadius = 0.35f;

    [Header("Visual & Effect Settings")]
    [SerializeField] private SpriteRenderer baseSpriteRenderer;
    [SerializeField] private Sprite destroyedBaseSprite;       // Ảnh nhà chính bị sập (tùy chọn)
    [SerializeField] private GameObject hitEffectPrefab;       // VFX khi quái chạm nhà chính
    [SerializeField] private GameObject explosionEffectPrefab; // VFX khi nhà chính về 0 mạng
    [SerializeField] private float explosionDuration = 1.2f;   // Thời gian chờ nổ xong mới hiện Game Over

    private bool _isDestroyed = false;

    // Sự kiện cập nhật UI (currentLives, maxLives)
    public static event Action<int, int> OnBaseHealthChanged;

    // Sự kiện báo cho GameManager hiện bảng Game Over sau khi nổ xong
    public static event Action OnBaseDestroyed;

    // Giữ cả 2 tên thuộc tính (Lives & Health) để tương thích với mọi script cũ của bạn
    public int CurrentLives => _currentLives;
    public int MaxLives => maxLives;
    public int CurrentHealth => _currentLives;
    public int MaxHealth => maxLives;
    public bool IsDestroyed => _isDestroyed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _currentLives = maxLives;

        if (baseSpriteRenderer == null)
        {
            baseSpriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void Start()
    {
        if (levelPath == null)
        {
            levelPath = FindFirstObjectByType<Path>();
        }

        OnBaseHealthChanged?.Invoke(_currentLives, maxLives);
    }

    private void Update()
    {
        if (_isDestroyed) return;

        CheckAndTrackEnemies();
    }

    private void CheckAndTrackEnemies()
    {
        bool hasPathEnd = levelPath != null && levelPath.PointsCount > 0;
        Vector3 basePosition = hasPathEnd ? levelPath.GetPosition(levelPath.PointsCount - 1) : transform.position;

        EnemyMovement[] enemies = FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None);
        for (int i = 0; i < enemies.Length; i++)
        {
            EnemyMovement enemy = enemies[i];
            if (enemy == null || !enemy.gameObject.activeInHierarchy) continue;

            // 1. Gắn tracker nếu quái chưa có
            EnemyReachBaseTracker tracker = enemy.GetComponent<EnemyReachBaseTracker>();
            if (tracker == null)
            {
                tracker = enemy.gameObject.AddComponent<EnemyReachBaseTracker>();
            }

            // 2. Kiểm tra nếu quái đã đi tới điểm cuối của Path
            if (!tracker.HasDamagedBase && Vector2.Distance(enemy.transform.position, basePosition) <= baseReachCheckRadius)
            {
                tracker.MarkDamagedBase();
                TakeDamage(livesLostPerEnemy);
                Destroy(enemy.gameObject);
            }
        }
    }

    /// <summary>
    /// Nếu nhà chính có gắn Collider2D (Is Trigger), bắt va chạm trực tiếp tại đây
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isDestroyed) return;

        if (!other.TryGetComponent<EnemyHealth>(out EnemyHealth enemyHealth))
        {
            enemyHealth = other.GetComponentInParent<EnemyHealth>();
        }

        if (enemyHealth != null && enemyHealth.CurrentHealth > 0)
        {
            EnemyReachBaseTracker tracker = enemyHealth.GetComponent<EnemyReachBaseTracker>();
            if (tracker != null && tracker.HasDamagedBase)
                return;

            if (tracker != null)
            {
                tracker.MarkDamagedBase();
            }

            // Trừ số mạng quy định (mặc định là 1 mạng) thay vì trừ theo máu quái
            TakeDamage(livesLostPerEnemy);
            Destroy(enemyHealth.gameObject);
        }
    }

    /// <summary>
    /// Trừ mạng nhà chính và kích hoạt hiệu ứng
    /// </summary>
    public void TakeDamage(int livesLost = 1)
    {
        if (_isDestroyed || livesLost <= 0) return;

        _currentLives = Mathf.Max(0, _currentLives - livesLost);
        OnBaseHealthChanged?.Invoke(_currentLives, maxLives);

        Debug.Log($"[PlayerBase] Quái lọt vào nhà (-{livesLost} mạng)! Mạng còn lại: {_currentLives}/{maxLives}");

        if (_currentLives > 0)
        {
            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }
        }
        else
        {
            _isDestroyed = true;
            StartCoroutine(ExplodeBaseRoutine());
        }
    }

    private IEnumerator ExplodeBaseRoutine()
    {
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        if (baseSpriteRenderer != null)
        {
            if (destroyedBaseSprite != null)
                baseSpriteRenderer.sprite = destroyedBaseSprite;
            else
                baseSpriteRenderer.enabled = false;
        }

        yield return new WaitForSecondsRealtime(explosionDuration);

        OnBaseDestroyed?.Invoke();
    }
}

/// <summary>
/// Tự động bắt trường hợp EnemyMovement tự gọi Destroy(gameObject) ở Waypoint cuối cùng
/// </summary>
[DisallowMultipleComponent]
public class EnemyReachBaseTracker : MonoBehaviour
{
    private EnemyHealth _enemyHealth;
    public bool HasDamagedBase { get; private set; }

    private void Awake()
    {
        _enemyHealth = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        HasDamagedBase = false;
    }

    public void MarkDamagedBase()
    {
        HasDamagedBase = true;
    }

    private void OnDestroy()
    {
        if (!gameObject.scene.isLoaded || PlayerBase.Instance == null || PlayerBase.Instance.IsDestroyed)
            return;

        if (HasDamagedBase || _enemyHealth == null)
            return;

        // Nếu quái bị Destroy khi máu vẫn > 0 (tức là đi hết đường chứ không phải bị trụ bắn chết)
        if (_enemyHealth.CurrentHealth > 0)
        {
            HasDamagedBase = true;
            PlayerBase.Instance.TakeDamage(1); // Trừ 1 mạng nhà chính
        }
    }
    

}