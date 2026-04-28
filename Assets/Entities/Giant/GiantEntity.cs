using Assets.Scripts.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiantEntity : CharacterEntity
{
    public Transform dirtSpawnerTransform;
    public override void move()
    {
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Attacking") && onGround) return;
        rb?.AddForce(transform.rotation * Vector3.forward * 10000 * Time.deltaTime * moveSpeed, ForceMode.Acceleration);
    }
    private void jump()
    {
        rb.AddForce(Vector3.up * 5000, ForceMode.Impulse);
    }
    public override void melee()
    {
        base.melee();
        if (aim == null) return;
        if(aim.entityType == EntityType.King)
        {
            var king = aim.GetComponent<KingEntity>();
            king.controller.thirdCamera.shake((12f / aim.getTheDistanceBetweenTwoEntities(this)) * Random.Range(3.3f, 3.6f));
        }
        Sounds.æﬁ»À‘“µÿ.playWithPitch(dirtSpawnerTransform.position);
        EffectType.SpreadingDirtEffect.summonEffectDirectly(dirtSpawnerTransform.position);
        rb.AddForce(Vector3.up * 1500, ForceMode.Impulse);
    }
}
