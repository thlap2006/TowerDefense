using UnityEngine;

/// <summary>
/// Trạm chuyển tiếp tạm thời: Chuyển mọi lệnh gọi LevelManager cũ sang GameManager, PlayerBase và EconomyManager mới
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public int CurrentLives => PlayerBase.Instance != null ? PlayerBase.Instance.CurrentLives : 0;
    public int CurrentGold => EconomyManager.Instance != null ? EconomyManager.Instance.CurrentGold : 0;
    public bool IsGameOver => GameManager.Instance != null && GameManager.Instance.IsGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void TakeBaseDamage(int damage)
    {
        if (PlayerBase.Instance != null)
            PlayerBase.Instance.TakeDamage(damage);
    }

    public void AddGold(int amount)
    {
        if (EconomyManager.Instance != null)
            EconomyManager.Instance.AddGold(amount);
    }

    public bool SpendGold(int cost)
    {
        if (EconomyManager.Instance != null)
            return EconomyManager.Instance.SpendGold(cost);

        return false;
    }

    public void TriggerVictory()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.TriggerVictory();
    }
}