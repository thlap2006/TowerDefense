using UnityEngine;

public class MagicProjectile : ProjectileBase
{
    private void Reset()
    {
        speed = 5f;
        hitDistance = 0.2f;
        rotateToTarget = true;
        rotationOffset = 0f;
        vfxLifetime = 3f;
    }

    protected override void ApplyDamage(Vector3 hitPosition)
    {
        if (target != null && DealDamageToEnemy(target.gameObject))
        {
            Debug.Log("Magic Projectile gây " + damage + " sát thương!");
        }
    }
}