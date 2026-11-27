using UnityEngine;

public class ArcherTower : TowerBase
{
    [Header("Projectile")]
    [SerializeField] private GameObject arrowPrefab;

    private void Reset()
    {
        attackRange = 5f;
        attackSpeed = 1f;
        damage = 25;
        idleStateName = "Idle";
        rangeGizmoColor = Color.yellow;
    }

    protected override void ExecuteAttack()
    {
        SpawnProjectile(arrowPrefab);
    }
}