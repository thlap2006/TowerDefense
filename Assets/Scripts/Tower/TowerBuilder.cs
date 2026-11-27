using UnityEngine;

public class TowerBuilder : MonoBehaviour
{
    public static TowerBuilder Instance;

    private TowerPlacement currentPlacement;

    private void Awake()
    {
        Instance = this;
    }

    public void SetCurrentPlacement(TowerPlacement placement)
    {
        currentPlacement = placement;
    }

    public void BuildTower(GameObject towerPrefab)
    {
        if (currentPlacement == null || towerPrefab == null)
            return;

        if (EconomyManager.Instance != null)
        {
            int towerCost = EconomyManager.Instance.GetTowerCost(towerPrefab);

            if (!EconomyManager.Instance.SpendGold(towerCost))
            {
                Debug.LogWarning($"Không đủ vàng để xây {towerPrefab.name}! Cần: {towerCost}G, Hiện có: {EconomyManager.Instance.CurrentGold}G");
                return;
            }
        }

        currentPlacement.BuildTower(towerPrefab);

        currentPlacement = null;
    }
}