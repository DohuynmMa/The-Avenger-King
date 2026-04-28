using Assets.Scripts.Utils;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public enum BulletType
{
    KingPistolBullet,
    BowlerRockBullet,
    None,
}
public class Bullet : MonoBehaviour
{
    [HideInInspector] public Entity shooter;//Entity发射后会设置
    [HideInInspector] public Rigidbody rb;
    [HideInInspector]public Vector3 direction;
    public BulletType bulletType;
    public bool isBreakBullet = false;
    public float damage = 0;
    public EffectType breakEffectType;
    public Sounds hitSound = Sounds.none;
    protected List<Entity> damagedEntity = new List<Entity>();
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if(rb != null ) rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }
    private void Start()
    {
        if (bulletType == BulletType.BowlerRockBullet)
        {
            DOVirtual.DelayedCall(2, () =>
            {
                breakBullet();
            });
        }
    }
    private void Update()
    {
        bulletFlying();
    }
    public virtual void OnCollisionStay(Collision collider)
    {
        if (collider.gameObject.tag != "Entity") return;
        var entity = collider.gameObject.GetComponent<Entity>();
        if (entity == null || shooter == null) return;
        if (entity == shooter) return;
        if (shooter.entityGroup != entity.entityGroup && !damagedEntity.Contains(entity))
        {
            damagedEntity.Add(entity);
            onHit(entity);
            if (hitSound != Sounds.none) hitSound.playWithPitch(transform.position);
            entity.setHitpoint(entity.hitpoint - damage);
            if (isBreakBullet)
            {
                breakBullet();
            }
        }
    }
    public virtual void breakBullet()
    {
        if (breakEffectType != EffectType.None)
        {
            breakEffectType.summonEffectDirectly(transform.position);
            EffectType.HurtSpreadingBloodEffect.summonEffectDirectly(transform.position);
        }
        Destroy(gameObject);
    }
    public virtual void bulletFlying()
    {
    }
    public virtual void onHit(Entity entity)
    {

    }
}
