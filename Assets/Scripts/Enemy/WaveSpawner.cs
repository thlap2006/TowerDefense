using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Wave
{
    public string waveName = "Wave 1";
    public GameObject enemyPrefab;
    public int enemyCount = 5;
    public float spawnInterval = 1.2f;
}

public class WaveSpawner : MonoBehaviour
{
    [Header("Path Reference (Tự động tìm từ Map Prefab)")]
    [SerializeField] private Path levelPath;

    [Header("Wave Configurations (Dự phòng nếu không dùng LevelData)")]
    [SerializeField] private List<Wave> waves = new List<Wave>();
    [SerializeField] private float timeBetweenWaves = 5f;

    private int currentWaveIndex = 0;
    private int totalWavesCount = 0;
    private bool isSpawning = false;
    private bool allWavesCompleted = false;

    public int CurrentWaveNumber => Mathf.Min(currentWaveIndex + 1, Mathf.Max(1, totalWavesCount));
    public int TotalWaves => totalWavesCount;
    public bool IsSpawning => isSpawning;
    public bool AllWavesCompleted => allWavesCompleted;

    private void Start()
    {
        StartCoroutine(RunWavesRoutine());
    }

    private IEnumerator RunWavesRoutine()
    {
        // Đợi 1 frame để GameManager kịp Instantiate(mapPrefab) trước khi tìm Path
        yield return null;

        if (levelPath == null)
        {
            levelPath = FindFirstObjectByType<Path>();
        }

        if (levelPath == null)
        {
            Debug.LogError("[WaveSpawner] Không tìm thấy Path trên bản đồ! Kiểm tra lại Map Prefab.");
            yield break;
        }

        // Kiểm tra xem GameManager có truyền LevelData sang không
        LevelData levelData = GameManager.Instance != null ? GameManager.Instance.CurrentLevelData : null;

        // Đợi 2 giây đầu màn chơi trước khi ra đợt 1
        yield return new WaitForSeconds(2f);

        if (levelData != null && levelData.waves != null && levelData.waves.Count > 0)
        {
            // ƯU TIÊN 1: Chạy theo cấu hình Waves trong file LevelData (LevelData_01, 02...)
            timeBetweenWaves = levelData.timeBetweenWaves;
            totalWavesCount = levelData.waves.Count;

            while (currentWaveIndex < totalWavesCount)
            {
                if (IsLevelFailed()) yield break;

                WaveConfig currentWave = levelData.waves[currentWaveIndex];
                Debug.Log($"--- Bắt đầu Đợt {currentWave.waveName} ({currentWaveIndex + 1}/{totalWavesCount}) ---");

                yield return StartCoroutine(SpawnLevelDataWave(currentWave));

                // Đợi đến khi toàn bộ quái của đợt này bị tiêu diệt (hoặc nhà chính nổ)
                yield return new WaitUntil(() => IsAllEnemiesCleared() || IsLevelFailed());

                if (IsLevelFailed()) yield break;

                currentWaveIndex++;

                if (currentWaveIndex < totalWavesCount)
                {
                    Debug.Log($"Đã dọn sạch đợt quái! Đợt tiếp theo sau {timeBetweenWaves} giây...");
                    yield return new WaitForSeconds(timeBetweenWaves);
                }
            }
        }
        else if (waves.Count > 0)
        {
            // ƯU TIÊN 2: Dự phòng chạy theo danh sách Waves nhập trực tiếp trên Inspector
            totalWavesCount = waves.Count;

            while (currentWaveIndex < totalWavesCount)
            {
                if (IsLevelFailed()) yield break;

                Wave currentWave = waves[currentWaveIndex];
                Debug.Log($"--- Bắt đầu {currentWave.waveName} ({currentWaveIndex + 1}/{totalWavesCount}) ---");

                yield return StartCoroutine(SpawnSingleWave(currentWave));

                yield return new WaitUntil(() => IsAllEnemiesCleared() || IsLevelFailed());

                if (IsLevelFailed()) yield break;

                currentWaveIndex++;

                if (currentWaveIndex < totalWavesCount)
                {
                    yield return new WaitForSeconds(timeBetweenWaves);
                }
            }
        }
        else
        {
            Debug.LogWarning("[WaveSpawner] Chưa có cấu hình đợt quái (Waves) nào trong LevelData hoặc Inspector!");
            yield break;
        }

        // Kiểm tra lần cuối: Nếu nhà chính chưa nổ và chưa Game Over thì mới báo Chiến Thắng
        if (!IsLevelFailed())
        {
            allWavesCompleted = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerVictory();
            }
        }
    }

    // Sinh quái theo cấu trúc nhiều nhóm (EnemyGroups) của LevelData
    private IEnumerator SpawnLevelDataWave(WaveConfig waveConfig)
    {
        isSpawning = true;

        foreach (EnemyGroup group in waveConfig.enemyGroups)
        {
            if (group == null || group.enemyPrefab == null) continue;

            for (int i = 0; i < group.count; i++)
            {
                if (IsLevelFailed())
                {
                    isSpawning = false;
                    yield break;
                }

                SpawnEnemy(group.enemyPrefab);

                if (i < group.count - 1 && group.spawnInterval > 0f)
                {
                    yield return new WaitForSeconds(group.spawnInterval);
                }
            }

            if (group.delayAfterGroup > 0f)
            {
                yield return new WaitForSeconds(group.delayAfterGroup);
            }
        }

        isSpawning = false;
    }

    private IEnumerator SpawnSingleWave(Wave wave)
    {
        isSpawning = true;

        for (int i = 0; i < wave.enemyCount; i++)
        {
            if (IsLevelFailed())
            {
                isSpawning = false;
                yield break;
            }

            SpawnEnemy(wave.enemyPrefab);
            yield return new WaitForSeconds(wave.spawnInterval);
        }

        isSpawning = false;
    }

    private void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null || levelPath == null || levelPath.PointsCount == 0) return;

        Vector3 spawnPos = levelPath.GetPosition(0);
        GameObject enemyObj = Instantiate(prefab, spawnPos, Quaternion.identity);

        if (enemyObj.TryGetComponent<EnemyMovement>(out EnemyMovement movement))
        {
            movement.SetupPath(levelPath);
        }
    }

    private bool IsAllEnemiesCleared()
    {
        return GameObject.FindGameObjectsWithTag("Enemy").Length == 0;
    }

    private bool IsLevelFailed()
    {
        bool baseDestroyed = PlayerBase.Instance != null && PlayerBase.Instance.IsDestroyed;
        bool gameOver = GameManager.Instance != null && GameManager.Instance.IsGameOver;
        return baseDestroyed || gameOver;
    }
}