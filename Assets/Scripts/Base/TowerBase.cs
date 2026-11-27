using UnityEngine;

public abstract class TowerBase : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] protected float attackRange = 5f;
    [SerializeField] protected float attackSpeed = 1f;
    [SerializeField] protected int damage = 25;
    [SerializeField] protected LayerMask enemyLayer;
    [Header("Animation")]
    [SerializeField] protected Animator animator;
    [SerializeField] protected string shootTrigger = "Shoot";
    [SerializeField] protected string idleStateName = "Idle";
    [SerializeField] protected string shootStateName = "Shoot_State";
    [SerializeField] protected float animationFinishFallback = 2f;

    [Header("Common Visuals & Fire Point")]
    [SerializeField] protected Transform firePoint;
    [SerializeField] protected GameObject shootVFXPrefab;
    [SerializeField] protected float vfxLifetime = 2f;

    [Header("Gizmos")]
    [SerializeField] protected Color rangeGizmoColor = Color.yellow;

    protected float attackTimer;
    protected float attackStartTime;
    protected GameObject currentTarget;

    protected bool isAttacking;
    protected bool attackExecutedThisCycle;
    protected bool finishEventReceived;

    protected Vector3 FireOrigin => firePoint != null ? firePoint.position : transform.position;

    protected virtual void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (animator == null)
        {
            Debug.LogError($"{gameObject.name}: Không tìm thấy Animator!", this);
        }
    }

    protected virtual void Update()
    {
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        FindTarget();

        if (isAttacking)
        {
            CheckAnimationFinished();
            return;
        }

        if (currentTarget == null || attackTimer > 0f || animator == null)
        {
            return;
        }

        StartAttack();
    }

    protected virtual void StartAttack()
    {
        isAttacking = true;
        attackExecutedThisCycle = false;
        finishEventReceived = false;
        attackStartTime = Time.time;

        attackTimer = 1f / Mathf.Max(attackSpeed, 0.01f);

        animator.ResetTrigger(shootTrigger);
        animator.SetTrigger(shootTrigger);
    }

    protected virtual void FindTarget()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

        float closestDistance = Mathf.Infinity;
        GameObject closestEnemy = null;

        foreach (Collider2D hit in hitColliders)
        {
            if (hit == null || !hit.gameObject.activeInHierarchy)
            {
                continue;
            }

            float distance = Vector2.Distance(transform.position, hit.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = hit.gameObject;
            }
        }

        currentTarget = closestEnemy;
    }

    public void Shoot()
    {
        if (!isAttacking || attackExecutedThisCycle)
        {
            return;
        }

        attackExecutedThisCycle = true;

        FindTarget();

        if (currentTarget == null)
        {
            return;
        }

        if (shootVFXPrefab != null)
        {
            GameObject effect = Instantiate(shootVFXPrefab, FireOrigin, Quaternion.identity);
            Destroy(effect, vfxLifetime);
        }

        ExecuteAttack();
    }

    // Hàm trừu tượng thống nhất tên là ExecuteAttack
    protected abstract void ExecuteAttack();

    // Hàm hỗ trợ bắn đạn dùng chung cho Archer, Canon, Wizard
    protected void SpawnProjectile(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogError($"{gameObject.name}: Chưa gán Projectile Prefab!", this);
            return;
        }

        GameObject projObj = Instantiate(prefab, FireOrigin, Quaternion.identity);
        ProjectileBase projectile = projObj.GetComponent<ProjectileBase>();

        if (projectile != null)
        {
            projectile.Initialize(currentTarget.transform, damage);
        }
        else
        {
            Debug.LogError($"Prefab {prefab.name} chưa gắn script kế thừa từ ProjectileBase!", projObj);
            Destroy(projObj);
        }
    }

    public void FinishShootAnimation()
    {
        finishEventReceived = true;
    }

    protected virtual void CheckAnimationFinished()
    {
        if (animator == null)
        {
            ResetAttackState();
            return;
        }

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        bool isIdle = stateInfo.IsName(idleStateName);

        if (isIdle && !animator.IsInTransition(0))
        {
            ResetAttackState();
            return;
        }

        bool hasLeftShootState = !string.IsNullOrEmpty(shootStateName) &&
                                 !stateInfo.IsName(shootStateName) &&
                                 !animator.IsInTransition(0);

        bool timeoutReached = Time.time - attackStartTime >= Mathf.Max(animationFinishFallback, 0.1f);

        if (timeoutReached && (finishEventReceived || hasLeftShootState))
        {
            ResetAttackState();
        }
    }

    protected virtual void ResetAttackState()
    {
        isAttacking = false;
        finishEventReceived = false;
        attackExecutedThisCycle = false;
        currentTarget = null;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = rangeGizmoColor;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}