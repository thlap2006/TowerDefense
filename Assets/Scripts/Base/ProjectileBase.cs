using UnityEngine;

public abstract class ProjectileBase : MonoBehaviour
{
    [Header("Base Projectile Settings")]
    [SerializeField] protected float speed = 8f;
    [SerializeField] protected float hitDistance = 0.2f;

    [Header("Rotation Settings")]
    [SerializeField] protected bool rotateToTarget = true;
    [SerializeField] protected float rotationOffset = 0f;

    [Header("Hit / Explosion VFX")]
    [SerializeField] protected GameObject hitVFXPrefab;
    [SerializeField] protected float vfxLifetime = 3f;

    protected Transform target;
    protected int damage;
    protected bool hasHit;

    // Hàm khởi tạo chuẩn dùng chung cho mọi loại đạn
    public virtual void Initialize(Transform newTarget, int newDamage)
    {
        target = newTarget;
        damage = newDamage;
    }

    // Giữ lại 3 hàm này để tương thích ngược 100% với code cũ của bạn
    public void SetTarget(Transform newTarget) => target = newTarget;
    public void SetDamage(int newDamage) => damage = newDamage;
    public virtual void Launch(Transform newTarget, int newDamage) => Initialize(newTarget, newDamage);

    protected virtual void Update()
    {
        if (hasHit)
        {
            return;
        }

        // Kiểm tra mục tiêu còn tồn tại và đang active hay không
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            Destroy(gameObject);
            return;
        }

        MoveTowardsTarget();
    }

    // Mặc định: Bay thẳng đuổi theo mục tiêu (Dùng cho Arrow và Magic)
    // Các đạn bay kiểu khác (như Cannon bay vòng cung) sẽ override hàm này
    protected virtual void MoveTowardsTarget()
    {
        Vector2 direction = (Vector2)(target.position - transform.position);
        float distance = direction.magnitude;

        if (distance <= hitDistance)
        {
            OnHitTarget(transform.position);
            return;
        }

        transform.position += (Vector3)direction.normalized * speed * Time.deltaTime;

        if (rotateToTarget && direction.sqrMagnitude > 0.0001f)
        {
            RotateTowardsDirection(direction);
        }
    }

    // Hàm hỗ trợ xoay đầu đạn theo vector hướng bay
    protected void RotateTowardsDirection(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + rotationOffset);
    }

    // Khi đạn chạm mục tiêu
    protected virtual void OnHitTarget(Vector3 hitPosition)
    {
        if (hasHit)
        {
            return;
        }

        hasHit = true;

        SpawnHitVFX(hitPosition);

        ApplyDamage(hitPosition);

        Destroy(gameObject);
    }

    protected virtual void ApplyDamage(Vector3 hitPosition)
    {
        if (target != null)
        {
            DealDamageToEnemy(target.gameObject);
        }
    }

    protected bool DealDamageToEnemy(GameObject enemyObj)
    {
        if (enemyObj == null) return false;

        EnemyHealth enemyHealth = enemyObj.GetComponent<EnemyHealth>();
        if (enemyHealth == null)
        {
            enemyHealth = enemyObj.GetComponentInParent<EnemyHealth>();
        }

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
            return true;
        }

        return false;
    }

    protected void SpawnHitVFX(Vector3 position)
    {
        if (hitVFXPrefab != null)
        {
            GameObject effect = Instantiate(hitVFXPrefab, position, Quaternion.identity);
            Destroy(effect, Mathf.Max(0.1f, vfxLifetime));
        }
    }
}