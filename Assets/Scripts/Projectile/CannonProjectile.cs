using UnityEngine;

public class CannonProjectile : ProjectileBase
{
    [Header("Cannon Arc & AoE Settings")]
    [SerializeField] private float arcHeight = 2.5f;
    [SerializeField] private float explosionRadius = 2f;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float journeyDuration;
    private float journeyTime;
    private bool launched;

    private void Reset()
    {
        speed = 8f; 
        vfxLifetime = 3f;
    }

    public override void Initialize(Transform newTarget, int newDamage)
    {
        base.Initialize(newTarget, newDamage);

        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        startPosition = transform.position;
        targetPosition = target.position;

        float distance = Vector2.Distance(startPosition, targetPosition);
        journeyDuration = Mathf.Max(distance / Mathf.Max(speed, 0.1f), 0.1f);

        journeyTime = 0f;
        launched = true;
    }

    protected override void MoveTowardsTarget()
    {
        if (!launched)
        {
            return;
        }

        targetPosition = target.position;
        journeyTime += Time.deltaTime;

        float progress = Mathf.Clamp01(journeyTime / journeyDuration);

        Vector3 position = Vector3.Lerp(startPosition, targetPosition, progress);

        position.y += 4f * arcHeight * progress * (1f - progress);

        Vector3 previousPosition = transform.position;
        transform.position = position;


        Vector2 direction = (Vector2)(position - previousPosition);
        if (direction.sqrMagnitude > 0.0001f)
        {
            RotateTowardsDirection(direction);
        }

        if (progress >= 1f)
        {
            OnHitTarget(targetPosition);
        }
    }

    protected override void ApplyDamage(Vector3 explosionPosition)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        int hitCount = 0;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null || !enemy.activeInHierarchy)
            {
                continue;
            }

            float distance = Vector2.Distance(explosionPosition, enemy.transform.position);
            if (distance <= explosionRadius)
            {
                if (DealDamageToEnemy(enemy))
                {
                    hitCount++;
                }
            }
        }

        Debug.Log($"Đạn đại bác phát nổ! Sát thương: {damage}, bán kính: {explosionRadius}, số mục tiêu trúng: {hitCount}");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.25f, 0.1f);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}