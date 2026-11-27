using System.Collections.Generic;
using UnityEngine;

public class LightningTower : TowerBase
{
    [Header("Lightning Specific Settings")]
    [SerializeField] private int maxTargets = 4;
    [SerializeField] private GameObject lightningHitVFXPrefab;

    [Header("Lightning Line")]
    [SerializeField] private bool useLightningLine = true;
    [SerializeField] private LineRenderer lightningLinePrefab; // Kéo LightningLinePrefab vừa tạo vào ô này!
    [SerializeField] private float lineLifetime = 0.15f;
    [SerializeField] private int lightningSegments = 5; // Số đoạn gấp khúc zíc-zắc (đặt = 1 nếu muốn đường thẳng)
    [SerializeField] private float jitterAmount = 0.2f; // Độ giật của tia sét

    private Material runtimeFallbackMaterial;

    private void Reset()
    {
        attackRange = 5f;
        attackSpeed = 1f;
        damage = 25;
        idleStateName = "Lightning_Idle";
        vfxLifetime = 1f;
        rangeGizmoColor = Color.cyan;
    }

    protected override void Awake()
    {
        base.Awake();

    }

    private void OnDestroy()
    {
        // Dọn dẹp Material tự tạo để tránh rò rỉ bộ nhớ (Memory Leak) khi trụ bị bán hoặc phá hủy
        if (runtimeFallbackMaterial != null)
        {
            Destroy(runtimeFallbackMaterial);
        }
    }

    protected override void ExecuteAttack()
    {
        List<GameObject> targets = GetNearestTargets();

        foreach (GameObject enemy in targets)
        {
            if (enemy == null || !enemy.activeInHierarchy)
            {
                continue;
            }

            Vector3 targetPosition = enemy.transform.position;

            if (useLightningLine)
            {
                CreateLightningLine(FireOrigin, targetPosition);
            }

            if (lightningHitVFXPrefab != null)
            {
                GameObject hitEffect = Instantiate(
                    lightningHitVFXPrefab,
                    targetPosition,
                    Quaternion.identity
                );
                Destroy(hitEffect, vfxLifetime);
            }

            // Dùng TryGetComponent gọn và tối ưu hơn GetComponent thông thường
            if (!enemy.TryGetComponent<EnemyHealth>(out EnemyHealth enemyHealth))
            {
                enemyHealth = enemy.GetComponentInParent<EnemyHealth>();
            }

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }

        Debug.Log($"LightningTower đánh {targets.Count} mục tiêu, mỗi mục tiêu nhận {damage} sát thương.");
    }

    private List<GameObject> GetNearestTargets()
    {
        // Đồng bộ với TowerBase: Dùng OverlapCircleAll và enemyLayer thay vì FindGameObjectsWithTag
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);
        List<GameObject> candidates = new List<GameObject>(hitColliders.Length);

        foreach (Collider2D hit in hitColliders)
        {
           

            // Tránh thêm trùng lặp nếu 1 con quái gắn nhiều hơn 1 Collider2D trên người
            if (!candidates.Contains(hit.gameObject))
            {
                candidates.Add(hit.gameObject);
            }
        }

        // Sắp xếp theo bình phương khoảng cách (sqrMagnitude) để không tốn CPU tính căn bậc hai
        Vector3 towerPos = transform.position;
        candidates.Sort((a, b) =>
        {
            float sqrDistA = ((Vector2)(a.transform.position - towerPos)).sqrMagnitude;
            float sqrDistB = ((Vector2)(b.transform.position - towerPos)).sqrMagnitude;
            return sqrDistA.CompareTo(sqrDistB);
        });

        int count = Mathf.Min(Mathf.Max(1, maxTargets), candidates.Count);
        return candidates.GetRange(0, count);
    }

    private void CreateLightningLine(Vector3 start, Vector3 end)
    {
        if (lightningLinePrefab == null)
        {
            Debug.LogWarning($"{gameObject.name}: Chưa kéo LightningLinePrefab vào Inspector!", this);
            return;
        }

        start.z = 0f;
        end.z = 0f;

        // Sinh ra tia sét từ Prefab bạn đã thiết kế sẵn
        LineRenderer line = Instantiate(lightningLinePrefab, Vector3.zero, Quaternion.identity);
        line.useWorldSpace = true;

        int segments = Mathf.Max(1, lightningSegments);
        line.positionCount = segments + 1;

        line.SetPosition(0, start);
        line.SetPosition(segments, end);

        // Tạo các điểm gấp khúc ở giữa để tia sét giật zíc-zắc tự nhiên
        for (int i = 1; i < segments; i++)
        {
            float t = (float)i / segments;
            Vector3 pointOnLine = Vector3.Lerp(start, end, t);
            Vector2 randomOffset = Random.insideUnitCircle * jitterAmount;
            line.SetPosition(i, pointOnLine + (Vector3)randomOffset);
        }

        Destroy(line.gameObject, lineLifetime);
    }
}