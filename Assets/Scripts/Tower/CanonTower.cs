using UnityEngine;

public class CanonTower : TowerBase
{
    [Header("Projectile")]
    [SerializeField] private GameObject cannonProjectilePrefab;

    private void Reset()
    {
        attackRange = 7f;
        attackSpeed = 0.5f;
        damage = 80;
        idleStateName = "Canon_Idle";
        shootStateName = "Canon_Tower";
        rangeGizmoColor = new Color(1f, 0.4f, 0.1f);
    }

    protected override void ExecuteAttack()
    {
        SpawnProjectile(cannonProjectilePrefab);
    }
}