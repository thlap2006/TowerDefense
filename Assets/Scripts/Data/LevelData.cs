using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData_01", menuName = "Tower Defense/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("1. Thông tin chung")]
    public int levelIndex = 1;
    public string levelName = "Màn 1: Bờ Biển";

    [Header("2. Tài nguyên & Nhà chính")]
    public int startingGold = 200;
    public int startingLives = 10;

    [Header("3. Bản đồ (Chứa Background, Path, Ô xây trụ, Nhà chính)")]
    public GameObject mapPrefab;

    [Header("4. Cấu hình các đợt quái (Waves)")]
    public float timeBetweenWaves = 5f;
    public List<WaveConfig> waves = new List<WaveConfig>();
}

[System.Serializable]
public class WaveConfig
{
    public string waveName = "Đợt 1";
    public List<EnemyGroup> enemyGroups = new List<EnemyGroup>();
}

[System.Serializable]
public class EnemyGroup
{
    public GameObject enemyPrefab;      // Prefab loại quái (Quái thường, Quái nhanh, Boss...)
    public int count = 5;               // Số lượng sinh ra
    public float spawnInterval = 1f;    // Khoảng cách thời gian giữa từng con (giây)
    public float delayAfterGroup = 2f;  // Nghỉ bao lâu trước khi sinh nhóm tiếp theo trong cùng 1 đợt
}