using UnityEngine;

[CreateAssetMenu(fileName = "EconomyConfig", menuName = "Scriptable Objects/EconomyConfig")]
public class EconomyConfig : ScriptableObject
{
    [Header("1. Cấu hình Vàng Khởi Đầu")]
    [Tooltip("Số vàng cấp cho người chơi khi bắt đầu màn chơi")]
    public int defaultStartingGold = 150;

    [Header("2. Cấu hình Vàng Thưởng Khi Diệt Quái")]
    [Tooltip("Số vàng thưởng cơ bản khi tiêu diệt 1 Enemy")]
    public int defaultEnemyGoldReward = 10;

    [Tooltip("Hệ số nhân vàng thưởng (1 = 100%, 1.5 = 150%)")]
    [Min(0f)]
    public float goldRewardMultiplier = 1f;

    [Tooltip("Nếu bật: Vàng thưởng sẽ tự động tăng theo MaxHealth của EnemyHealth (Quái máu càng trâu thưởng càng nhiều vàng)")]
    public bool scaleRewardByEnemyMaxHealth = true;

    [Tooltip("Mốc máu chuẩn của quái cơ bản (trong EnemyHealth mặc định maxHealth = 100)")]
    [Min(1)]
    public int baseHealthReference = 100;

    [Header("3. Cấu hình Giá Xây Tháp (Tower Costs)")]
    public int archerTowerCost = 100;
    public int wizardTowerCost = 125;
    public int lightningTowerCost = 150;
    public int canonTowerCost = 175;
    public int defaultTowerCost = 100;

    /// <summary>
    /// Hàm tính toán số vàng thưởng thực tế khi một EnemyHealth bị tiêu diệt.
    /// Kết hợp giữa lượng máu tối đa (MaxHealth) của quái và hệ số nhân trong Config.
    /// </summary>
    public int CalculateRewardForEnemy(EnemyHealth enemyHealth)
    {
        float rawReward = defaultEnemyGoldReward;

        // Nếu bật chế độ tính vàng theo máu quái và tham chiếu EnemyHealth hợp lệ
        if (scaleRewardByEnemyMaxHealth && enemyHealth != null && baseHealthReference > 0)
        {
            // Tỉ lệ máu của quái so với mốc chuẩn (VD: Quái 200 HP / 100 HP chuẩn = gấp 2 lần vàng cơ bản)
            float healthRatio = (float)enemyHealth.MaxHealth / baseHealthReference;
            rawReward = defaultEnemyGoldReward * healthRatio;
        }

        // Nhân với hệ số thưởng toàn cục và làm tròn thành số nguyên (đảm bảo tối thiểu nhận 1 vàng)
        int finalReward = Mathf.RoundToInt(rawReward * goldRewardMultiplier);
        return Mathf.Max(1, finalReward);
    }
}