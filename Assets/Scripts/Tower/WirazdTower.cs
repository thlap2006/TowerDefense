using UnityEngine;

public class WizardTower : TowerBase
{
    [Header("Projectile")]
    [SerializeField] private GameObject magicProjectilePrefab;

    private void Reset()
    {
        attackRange = 6f;
        attackSpeed = 0.5f;
        damage = 60;
        idleStateName = "W Idle";
        shootStateName = "Wirazd_Fire";
        animationFinishFallback = 1.5f;
        rangeGizmoColor = new Color(0.7f, 0.2f, 1f);
    }

    protected override void ExecuteAttack()
    {
        SpawnProjectile(magicProjectilePrefab);
    }
}