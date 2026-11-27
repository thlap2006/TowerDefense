using UnityEngine;

public class ArrowProjectile : ProjectileBase
{
    private void Reset()
    {
        speed = 8f;
        hitDistance = 0.2f;
        rotateToTarget = true;
        rotationOffset = 0f;
        vfxLifetime = 3f;
    }

    protected override void ApplyDamage(Vector3 hitPosition)
    {
        if (target != null && DealDamageToEnemy(target.gameObject))
        {
            Debug.Log("Arrow gây " + damage + " damage");
        }
    }
}