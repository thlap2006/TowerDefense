
using UnityEngine;

public class TowerPlacement : MonoBehaviour
{
    [SerializeField] private GameObject towerSelectionPanel;
    [SerializeField] private Vector2 panelOffset = new Vector2(0, 0);
    private void Awake()
    {
        // Nếu chưa gán hoặc đang gán nhầm vào file Prefab trong thư mục Project (!scene.IsValid())
        if (towerSelectionPanel == null || !towerSelectionPanel.scene.IsValid())
        {
            // Tìm tất cả đối tượng trên Canvas (bao gồm cả đối tượng đang bị ẩn SetActive(false))
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                Transform[] allChildren = canvas.GetComponentsInChildren<Transform>(true);
                foreach (Transform child in allChildren)
                {
                    if (child.name == "TowerSelectionPanel")
                    {
                        towerSelectionPanel = child.gameObject;
                        break;
                    }
                }
            }
        }
    }
    private void OnMouseDown()
    {
        if (towerSelectionPanel == null || TowerBuilder.Instance == null || Camera.main == null)
            return;

        towerSelectionPanel.SetActive(true);
        TowerBuilder.Instance.SetCurrentPlacement(this);

        RectTransform panel = towerSelectionPanel.GetComponent<RectTransform>();
        RectTransform canvas = panel.parent as RectTransform;

        if (panel == null || canvas == null)
            return;

        Vector2 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        Vector2 localPos;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas, screenPos, null, out localPos
        );


        float width = panel.rect.width;
        float height = panel.rect.height;

        localPos.x -= width * (panel.pivot.x - 0.5f);
        localPos.y -= height * (panel.pivot.y - 0.5f);

        localPos.x = Mathf.Clamp(
            localPos.x,
            canvas.rect.xMin + width * 0.5f,
            canvas.rect.xMax - width * 0.5f
        );

        localPos.y = Mathf.Clamp(
            localPos.y,
            canvas.rect.yMin + height * 0.5f,
            canvas.rect.yMax - height * 0.5f
        );

        panel.position = canvas.TransformPoint(localPos);
    }

    public bool TryBuildTower(GameObject towerPrefab, int towerCost)
    {
        if (towerPrefab == null)
        {
            Debug.LogError("Chưa chọn Tower Prefab!");
            return false;
        }

        if (EconomyManager.Instance != null && !EconomyManager.Instance.SpendGold(towerCost))
        {
            Debug.LogWarning($"Không đủ vàng để xây {towerPrefab.name} (Cần {towerCost}G)!");
            return false;
        }

        BuildTower(towerPrefab);
        return true;
    }
    public void BuildTower(GameObject towerPrefab)
    {
        if (towerPrefab == null)
        {
            Debug.LogError("Chưa chọn Tower Prefab!");
            return;
        }

        Instantiate(towerPrefab, transform.position, Quaternion.identity);
        gameObject.SetActive(false);
        towerSelectionPanel.SetActive(false);
    }
}
