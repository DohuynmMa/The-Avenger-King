using Assets.Scripts.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KingTowerObject : WorldObject
{
    public float implosionRange = 40;
    public float implosionDamage = 10;
    public override void Update()
    {
        if (canBeCarriedOrThrew)
        {
            if (isBeingCarried && carryingPoint != null)
            {
                rb.isKinematic = true;
                var acPos = carryingPoint.position;
                acPos.x += carryingPosOffsetX;
                acPos.y += carryingPosOffsetY;
                if (!GameManager.Instance.kingEntity.onGround && !GameManager.Instance.kingEntity.isJumping()) acPos.y += 0.8f;
                transform.position = acPos;
                bc.isTrigger = true;
            }
            else if (isFlying)
            {
                if (onGround)
                {
                    onThrowEnded();
                }
                rb.isKinematic = false;
                bc.isTrigger = false;
            }
            else
            {
                rb.isKinematic = false;
                bc.isTrigger = false;
            }
        }
    }
    public override void onThrowEnded()
    {
        foreach(var e in Utils.getAllEntities())
        {
            if (thrower == null || e == null) continue;
            if (e == thrower || e.entityGroup == thrower.entityGroup) continue;
            if(Vector3.Distance(e.getEntityBoxColliderPos(),GetComponent<BoxCollider>().bounds.center) <= implosionRange)
            {
                print("Object Damaged An Entity");
                e.rb.AddForce(((e.getEntityBoxColliderPos() - transform.position).normalized + Vector3.up) * (2 / Vector3.Distance(e.getEntityBoxColliderPos() , transform.position)) * 45000, ForceMode.Impulse);
                e.setHitpoint(e.hitpoint - implosionDamage);
                EffectType.HurtSpreadingBloodEffect.summonEffectDirectly(e.getEntityBoxColliderPos());
            }
        }
        base.onThrowEnded();
    }
}
