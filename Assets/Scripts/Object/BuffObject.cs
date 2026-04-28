using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;
public class BuffObject : WorldObject
{
    public BuffType addBuffType = BuffType.None;
    public float autoDestroyTime = 20f;
    private float destroyTimer = 0;
    public float buffDuration = 3f;
    public EntityType affectEntityType = EntityType.King;//To Replace With List
    public bool affectOwnEntity = true;
    public bool affectEnemyEntity = false;
    public override void Update()
    {
        destroyTimer += Time.deltaTime;
        if(destroyTimer >= autoDestroyTime)
        {
            Destroy(gameObject);
        }
        base.Update();
    }
    public override void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Entity"))
        {
            var entity = collision.gameObject.GetComponent<Entity>();
            if (entity != null)
            {
                if(entity.entityType == affectEntityType && ((entity.entityGroup == EntityGroup.Own && affectOwnEntity) || (entity.entityGroup == EntityGroup.Enemy && affectEnemyEntity)) && entity.hitpoint != 0)
                {
                    if (addBuffType != BuffType.None)
                    {
                        if(BuffManager.Instance.followingEffect != null) Destroy(BuffManager.Instance.followingEffect.gameObject);
                        InGameUI.Instance.currentBuffEffectUI.gameObject.SetActive(false);
                        InGameUI.Instance.currentBuffEffectUI.sprite = null;
                        BuffManager.Instance.followingEffect = null;
                        BuffManager.Instance.clearBuff(entity);
                        BuffManager.Instance.addBuff(entity, buffDuration, addBuffType);
                    }
                    Destroy(gameObject);
                }
            }
        }
        base.OnCollisionStay(collision);
    }
}
