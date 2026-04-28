using Assets.Scripts.Utils;
using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
public enum EntityGroup
{
    Own,
    Enemy
}
public enum EntityType
{
    King,
    Bowler,
    Goblin,
    Skeleton,
    Giant
}
public class Entity : MonoBehaviour
{
    [HideInInspector]public Animator anim;
    [HideInInspector]public Rigidbody rb;
    [HideInInspector]public BoxCollider boxCollider;

    public Entity aim;
    public EntityGroup entityGroup = EntityGroup.Enemy;
    public EntityType entityType;
    public Action onLand;
    public float hitpoint;
    public float maxHitpoint;
    public float attackRange;
    public float sightRange;
    public float meleeDamage;
    public float bulletDamage;

    public BulletType shootingBulletType = BulletType.None;
    public EffectType hitEffectType = EffectType.None;
    public EffectType dieEffectType = EffectType.DieSpreadingBloodEffect;

    public bool hasDieAnimation = false;
    public bool onGround = false;
    public List<Buff> buffList;

    public virtual void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();
    }
    public virtual void Start()
    {
        hitpoint = maxHitpoint;
    }
    public virtual void Update()
    {
        think();
    }
    public virtual void think()
    {
        if(hitpoint <= 0)
        {
            if (anim != null && hasDieAnimation) anim.SetBool("Die", true);
            else entityDie();
            return;
        }
        if (aim == null)
        {
            aim = findTheClosestAim();
            return;
        }
        if (aim.getTheDistanceBetweenTwoEntities(this) > sightRange || aim.hitpoint <= 0 || aim.entityGroup == entityGroup)
        {
            aim = null;
            return;
        }
        faceToAim();
        attack();
    }
    public virtual void entityDie()
    {
        if (entityGroup == EntityGroup.Enemy)
        {
            var gm = GameManager.Instance;
            gm.killedEnemyCount++;
            gm.currentEnemyCount--;
            InGameUI.Instance.updateScore();
            InGameUI.Instance.updateLevel();
            if (UnityEngine.Random.Range(0, 20) == 5)
            {
                gm.summonRandomBuffObject(this.getEntityBoxColliderPos());
            }
        }
        if (dieEffectType != EffectType.None)
        {
            dieEffectType.summonEffectDirectly(this.getEntityBoxColliderPos());
        }
        Destroy(gameObject);
    }
    public virtual void setHitpoint(float hitpoint)
    {
        this.hitpoint = hitpoint <= maxHitpoint ? hitpoint : maxHitpoint;
        Sounds.砍肉.playWithPitch(this.getEntityBoxColliderPos());
        if (anim != null)
        {
            anim.SetBool("Attacking",false);
            anim.SetTrigger("Hurt");
        }
    }
    public virtual void attack()
    {
        if (anim != null) anim.SetBool("Attacking", !isHurting() && canAttack());
    }
    public virtual bool canAttack()
    {
        if (aim != null)
        {
            return aim.getTheDistanceBetweenTwoEntities(this) <= attackRange;
        }
        else return false;
    }
    public virtual bool canMove()
    {
        bool canMove = false;
        canMove = !canAttack();
        if (aim == null || isHurting()) canMove = false;
        if (anim != null) anim.SetBool("Moving", canMove);
        return canMove;
    }
    public virtual Entity findTheClosestAim()
    {
        Entity closestAim = null;
        float minDis = Mathf.Infinity;
        foreach(var e in Utils.getAllEntities())
        {
            if(e == null) continue;
            if (e.entityGroup == entityGroup || e.hitpoint <= 0 || e.getTheDistanceBetweenTwoEntities(this) > sightRange || e == this) continue;
            var distance = e.getTheDistanceBetweenTwoEntities(this);
            if (distance < minDis)
            {
                minDis = distance;
                closestAim = e;
            }
        }
        return closestAim;
    }
    public virtual void faceToAim()
    {
        if(anim == null || aim == null) return;
        Vector3 direction = aim.transform.position - transform.position;
        if (direction == Vector3.zero) return;
        var tRot = Quaternion.LookRotation(direction);
        tRot.z = 0; tRot.x = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, tRot, 10000 * Time.deltaTime / 900);
    }
    public virtual void shoot()
    {

    }
    public virtual void melee()
    {
        if (aim != null && aim.getTheDistanceBetweenTwoEntities(this) <= attackRange && !isHurting())
        {
            if (hitEffectType != EffectType.None) hitEffectType.summonEffectDirectly(aim.getEntityBoxColliderPos());
            aim.setHitpoint(aim.hitpoint - meleeDamage);
        }
    }
    public virtual bool isHurting()
    {
        if (anim == null)
        {
            print("anim = null");
            return false;
        }
        return anim.GetCurrentAnimatorStateInfo(0).IsName("impact");
    }
    public virtual bool isAttacking()
    {
        return false;
    }
    public void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            return;
        }
        if (collision.gameObject.CompareTag("Object"))
        {
            var obj = collision.gameObject.GetComponent<WorldObject>();
            if (obj != null)
            {
                if (obj.onGround) 
                {
                    onGround = true;
                    return;
                }
            }
        }
        if (collision.gameObject.CompareTag("Entity"))
        {
            var e = collision.gameObject.GetComponent<Entity>();
            if (e != null)
            {
                if (e.onGround)
                {
                    onGround = true;
                    return;
                }
            }
        }
        onGround = false;
    }
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onLand?.Invoke();
            onGround = true;
            Sounds.落地.playWithPitch(this.getEntityBoxColliderPos());
            return;
        }
        if (collision.gameObject.CompareTag("Object"))
        {
            var obj = collision.gameObject.GetComponent<WorldObject>();
            if (obj != null)
            {
                if (obj.onGround)
                {
                    onLand?.Invoke();
                    onGround = true;
                    Sounds.落地.playWithPitch(this.getEntityBoxColliderPos());
                    return;
                }
            }
        }
        if (collision.gameObject.CompareTag("Entity"))
        {
            var e = collision.gameObject.GetComponent<Entity>();
            if (e != null)
            {
                if (e.onGround)
                {
                    onLand?.Invoke();
                    onGround = true;
                    Sounds.落地.playWithPitch(this.getEntityBoxColliderPos());
                    return;
                }
            }
        }
    }
    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onLand?.Invoke();
            onGround = false;
            return;
        }
        if (collision.gameObject.CompareTag("Object"))
        {
            var obj = collision.gameObject.GetComponent<WorldObject>();
            if (obj != null)
            {
                if (obj.onGround)
                {
                    onLand?.Invoke();
                    onGround = false;
                    return;
                }
            }
        }
        if (collision.gameObject.CompareTag("Entity"))
        {
            var e = collision.gameObject.GetComponent<Entity>();
            if (e != null)
            {
                if (e.onGround)
                {
                    onLand?.Invoke();
                    onGround = false;
                    return;
                }
            }
        }
    }
    /// <summary>
    /// 通过动画播放音效
    /// </summary>
    /// <param name="id"></param>
    private void playSoundsRandomPitchByAnim(int id)
    {
        SoundsManager.playSoundsWithPitch(id,this.getEntityBoxColliderPos());
    }

}
