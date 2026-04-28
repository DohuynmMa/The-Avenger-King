using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;
using Assets.Scripts.Utils;
public class PistolBullet : Bullet
{
    [SerializeField]private float flyingSpeed = 1f;
    public override void bulletFlying()
    {
        base.bulletFlying();
        direction = shooter.aim.getEntityBoxColliderPos() - transform.position;
        transform.Translate(direction.normalized * flyingSpeed * Time.deltaTime);
    }
    public override void OnCollisionStay(Collision collider)
    {
    }
    private void OnTriggerStay(Collider collider)
    {
        if (collider.gameObject.tag != "Entity") return;
        var entity = collider.gameObject.GetComponent<Entity>();
        if (entity == null || shooter == null) return;
        if (entity == shooter) return;
        if (shooter.entityGroup != entity.entityGroup && !damagedEntity.Contains(entity))
        {
            damagedEntity.Add(entity);
            onHit(entity);
            //if (hitSound != Sounds.none) hitSound.playWithPitch();
            entity.setHitpoint(entity.hitpoint - damage);
            if (isBreakBullet)
            {
                breakBullet();
            }
        }
    }
}
