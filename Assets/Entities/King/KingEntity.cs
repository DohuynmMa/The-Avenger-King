
using Assets.Scripts.Utils;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class KingEntity : CharacterEntity
{
    public KingController controller;
    public GameObject leftPistol;
    public GameObject rightPistol;
    public bool isCarryingObject = false;
    public WorldObject carryingObject;
    public GameObject currentFiringPistol;
    public GameObject leftPistolMuzzleParticleBox;
    public GameObject rightPistolMuzzleParticleBox;
    public Transform carryPoint;


    private bool canCombo = true;
    public override void Start()
    {
        base.Start();
        canCombo = true;
    }
    public override void Awake()
    {
        base.Awake();
        controller = GetComponent<KingController>();
    }
    public override void Update()
    {
        base.Update();
        trailUpdate();
    }
    public override void think()
    {
        if (hitpoint <= 0)
        {
            anim.SetBool("die", true);
            return;
        }
        if (isAttacking()) faceToAim();
    }
    public bool isJumping()
    {
        if (anim == null)
        {
            print("anim = null");
            return false;
        }
        return !(!anim.GetBool("jumping") && Mathf.Abs(rb.velocity.y) <= 0.2f);
    }
    public bool isRolling()
    {
        if (anim == null)
        {
            print("anim = null");
            return false;
        }
        return anim.GetCurrentAnimatorStateInfo(3).IsName("rolling");
    }
    public override bool isAttacking()
    {
        if (anim == null)
        {
            print("anim = null");
            return false;
        }
        return anim.GetCurrentAnimatorStateInfo(1).IsName("Pistol.PistolShooting1")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("Pistol.PistolShooting2")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("Pistol.PistolShooting3")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("Pistol.PistolShooting4")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("PistolMelee.Melee1")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("PistolMelee.Melee2")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("PistolMelee.Melee3")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("special.ThrowTower")
            || !canCombo;
    }
    public bool isMeleing()
    {
        if (anim == null)
        {
            print("anim = null");
            return false;
        }
        return anim.GetCurrentAnimatorStateInfo(1).IsName("PistolMelee.Melee1")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("PistolMelee.Melee2")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("PistolMelee.Melee3");
    }
    public bool isShooting()
    {
        if (anim == null)
        {
            print("anim = null");
            return false;
        }
        return anim.GetCurrentAnimatorStateInfo(1).IsName("Pistol.PistolShooting1")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("Pistol.PistolShooting2")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("Pistol.PistolShooting3")
            || anim.GetCurrentAnimatorStateInfo(1).IsName("Pistol.PistolShooting4");
    }
    public bool isStartingToAttack()
    {
        if(anim == null)
        {
            return  false;
        }
        return anim.GetCurrentAnimatorStateInfo(0).IsName("StartToAttack");
    }
    public void shoot_Single()
    {
        controller.thirdCamera.shake(Random.Range(1.2f,1.5f));
        canCombo = false;
        var isMoving = controller.playerController.Keyboard.Move.ReadValue<Vector3>() != Vector3.zero;
        if (!BuffManager.Instance.hasBuff(this, BuffType.Rage) && !BuffManager.Instance.hasBuff(this, BuffType.NurlMe)) rb.AddForce(transform.rotation * Vector3.back * (isMoving ? 0 : 200000) * Time.deltaTime * moveSpeed, ForceMode.Acceleration);
        var summonP = anim.GetInteger("pistol attacking temp") == 2 ? leftPistolMuzzleParticleBox : rightPistolMuzzleParticleBox;
        var p1 = EffectType.KingShootingLightEffect.summonEffectDirectly(summonP.transform.position);
        var fb = EffectType.FallingBulletEffect.summonEffectDirectly(summonP.transform.position);
        fb.transform.localScale *= Random.Range(0.7f, 0.9f);
        p1.transform.SetParent(summonP.transform);
        Sounds.Ç¹»÷.playWithPitch(p1.transform.position, Random.Range(0.75f, 1.25f), 0.2f);
        aim = findTheClosestAim();
        currentFiringPistol = anim.GetInteger("pistol attacking temp") == 2 ? leftPistol : rightPistol;
        shoot();
    }
    public void shoot_Double()
    {
        controller.thirdCamera.shake(Random.Range(1.2f, 1.5f));
        canCombo = false;
        var isMoving = controller.playerController.Keyboard.Move.ReadValue<Vector3>() != Vector3.zero;
        if(!BuffManager.Instance.hasBuff(this,BuffType.Rage) && !BuffManager.Instance.hasBuff(this, BuffType.NurlMe)) rb.AddForce(transform.rotation * Vector3.back * (isMoving ? 0 : 400000) * Time.deltaTime, ForceMode.Acceleration);
        var p1 = EffectType.KingShootingLightEffect.summonEffectDirectly(leftPistolMuzzleParticleBox.transform.position);
        var fb1 = EffectType.FallingBulletEffect.summonEffectDirectly(leftPistolMuzzleParticleBox.transform.position);
        p1.transform.SetParent(leftPistolMuzzleParticleBox.transform);
        var p2 = EffectType.KingShootingLightEffect.summonEffectDirectly(rightPistolMuzzleParticleBox.transform.position);
        var fb2 = EffectType.FallingBulletEffect.summonEffectDirectly(rightPistolMuzzleParticleBox.transform.position);
        fb1.transform.localScale *= Random.Range(0.7f, 0.9f);
        fb2.transform.localScale *= Random.Range(0.7f, 0.9f);
        p2.transform.SetParent(rightPistolMuzzleParticleBox.transform);
        Sounds.Ç¹»÷.playWithPitch(p1.transform.position, Random.Range(0.75f, 1.25f), 0.2f);
        Sounds.Ç¹»÷.playWithPitch(p2.transform.position, Random.Range(0.75f, 1.25f), 0.2f);
        aim = findTheClosestAim();
        currentFiringPistol = leftPistol;
        shoot();
        currentFiringPistol = rightPistol;
        shoot();
    }
    public void shoot_Special()
    {
        controller.thirdCamera.shake(Random.Range(0.8f, 0.9f));
        canCombo = false;
        var accurateParent = Random.Range(0, 2) == 1 ? leftPistolMuzzleParticleBox : rightPistolMuzzleParticleBox;
        var p1 = EffectType.KingShootingLightEffect.summonEffectDirectly(accurateParent.transform.position);
        var fb = EffectType.FallingBulletEffect.summonEffectDirectly(accurateParent.transform.position);
        fb.transform.localScale *= Random.Range(0.7f, 0.9f);
        p1.transform.SetParent (accurateParent.transform);
        Sounds.Ç¹»÷.playWithPitch(p1.transform.position, Random.Range(0.75f, 1.25f), 0.2f);
        aim = findTheClosestAim();
        currentFiringPistol = accurateParent;
        shoot();
    }
    public void onShootEnd()
    {
        canCombo = true;
        anim.SetInteger("pistol attacking temp", 0);
        anim.SetInteger("pistol melee attack temp", 0);
    }
    public void onMeleeEnd()
    {
        canCombo = true;
        anim.SetInteger("pistol attacking temp", 0);
        anim.SetInteger("pistol melee attack temp", 0);
    }
    public override void move()
    {
        var playerController = controller.playerController;
        var thirdCamera = controller.thirdCamera;
        var fixedSpeed = controller.fixedSpeed;
        var moveVec = playerController.Keyboard.Move.ReadValue<Vector3>();
        if (moveVec != Vector3.zero)
        {
            if (thirdCamera == null) return;
            var cameraAngle = thirdCamera.thirdCamera.m_XAxis.Value * Mathf.Deg2Rad;
            var tRot = Quaternion.LookRotation(Quaternion.LookRotation(moveVec) * new Vector3(Mathf.Sin(cameraAngle), 0, Mathf.Cos(cameraAngle)));
            if(!isAttacking() || aim == null)transform.rotation = Quaternion.Slerp(transform.rotation, tRot, fixedSpeed * Time.deltaTime * moveSpeed / 900);
            rb.AddForce((isAttacking() && aim != null ? tRot : transform.rotation) * Vector3.forward * fixedSpeed * Time.deltaTime * moveSpeed, ForceMode.Acceleration);
        }
        if (isStartingToAttack()) return;
        anim.SetBool("moving", moveVec != Vector3.zero);
    }
    public override void setHitpoint(float hitpoint)
    {
        InGameUI.Instance.updateHpBar();
        Sounds.¿³Èâ.playWithPitch(this.getEntityBoxColliderPos());
        anim.SetTrigger("Hurt");
        this.hitpoint = hitpoint <= maxHitpoint ? hitpoint : maxHitpoint;
    }
    public override void melee()
    {
        base.melee();
        if (aim != null && aim.getTheDistanceBetweenTwoEntities(this) <= attackRange)
        {
            controller.thirdCamera.shake(Random.Range(2.7f, 3.1f));
            aim.rb.AddForce(transform.rotation * Vector3.forward * 500, ForceMode.Impulse);
            if (hitEffectType != EffectType.None) hitEffectType.summonEffectDirectly(aim.getEntityBoxColliderPos());
            aoeMelee(attackRange);
        }
        rb.AddForce(transform.rotation * Vector3.forward * 1500, ForceMode.Impulse);
        currentFiringPistol = rightPistol;
        canCombo = false;
    }
    private void aoeMelee(float range = 1)
    {
        foreach(var e in Utils.getAllEntities(EntityGroup.Enemy))
        {
            if(e.getTheDistanceBetweenTwoEntities(aim) <= range && e != aim)
            {
                if (hitEffectType != EffectType.None) hitEffectType.summonEffectDirectly(e.getEntityBoxColliderPos());
                e.setHitpoint(e.hitpoint - meleeDamage);
            }
        }
    }
    public override void shoot()
    {
        if (aim == null || aim.getTheDistanceBetweenTwoEntities(this) > attackRange) return;
        var bulletPrefab = Utils.findBulletPrefabByType(shootingBulletType);
        var bullet = Instantiate(bulletPrefab);
        var accuratePos = currentFiringPistol != null ? currentFiringPistol.transform.position : this.getEntityBoxColliderPos();
        var direction = aim.getEntityBoxColliderPos() - (currentFiringPistol != null ? currentFiringPistol.transform.position : this.getEntityBoxColliderPos());
        if (direction == Vector3.zero) return;
        bullet.direction = direction;
        bullet.transform.position = accuratePos;
        bullet.shooter = this;
        bullet.damage = bulletDamage;
    }
    public override void entityDie()
    {
        GameManager.Instance.gameOver();
        base.entityDie();
    }
    private void trailUpdate()
    {
        if (currentFiringPistol == null) return;
        var t = currentFiringPistol.GetComponent<TrailRenderer>();
        if(t == null) return;
        t.time = isMeleing() ? 0.5f : 0;
    }
    private void changeSpeedWhenHit()
    {
        //if (aim != null) anim.speed = 0.5f;
    }
    private void changeSpeedWhenHitEnd()
    {
        //anim.speed = 1f;
    }
    public void carryObject()
    {
        if (isAttacking()) return;
        foreach(var o in Utils.getAllWorldObjects())
        {
            if(!o.canBeCarriedOrThrew) continue;
            if(Vector3.Distance(o.transform.position,this.getEntityBoxColliderPos()) <= 8)
            {
                var obj = o.GetComponent<WorldObject>();
                if(obj != null)
                {
                    if (obj.isFlying || obj.isBeingCarried) continue;
                    obj.transform.rotation = Quaternion.identity;
                    isCarryingObject = true;
                    obj.isBeingCarried = true;
                    obj.carryingPoint = carryPoint;
                    carryingObject = obj;
                }
                anim.SetTrigger("CarryObject");
                break;
            }
        }
    }
    public void throwCarryingObject()
    {
        if (isAttacking()) return;
        if(carryingObject != null && isCarryingObject)
        {
            isCarryingObject = false;
            anim.SetTrigger("ThrowObject");
            carryingObject.rb.AddForce(Vector3.up * 20000, ForceMode.Impulse);
            rb.AddForce(Vector3.up * 20000, ForceMode.Impulse);
            aim = findTheClosestAim();
            var oldRange = attackRange;
            attackRange = 9999;
            boxCollider.isTrigger = true;
            rb.useGravity = false;
            controller.thirdCamera.fakeScroll = -0.1f;
            var oldFov = controller.thirdCamera.thirdCamera.m_Lens.FieldOfView;
            controller.thirdCamera.destFov = 90;
            DOVirtual.DelayedCall(1.5f, () =>
            {
                carryingObject.thrower = this;
                carryingObject.isBeingCarried = false;
                carryingObject.isFlying = true;
                carryingObject.rb.isKinematic = false;
                carryingObject.bc.isTrigger = false;
                carryingObject.onLand = null;
                carryingObject.onLand += () =>
                {
                    carryingObject.onThrowEnded();
                    var acp = carryingObject.transform.position;
                    acp.y += 2.5f;
                    EffectType.KingTowerLandEffect.summonEffectDirectly(acp);
                    var s = Sounds.·ÀÓùËþ±¬Õ¨.playWithPitch(acp);
                    s.source.maxDistance = 500f;
                    carryingObject.onLand = null;
                };
                Vector3 d;
                if (aim == null)
                {
                    print("null aim");
                    d = Vector3.down;
                }
                else
                {
                    d = aim.getEntityBoxColliderPos() - carryPoint.position;
                }
                carryingObject.rb.AddForce(Quaternion.LookRotation(d) * Vector3.forward * 98888f, ForceMode.Impulse);
                DOVirtual.DelayedCall(1f, () =>
                {
                    attackRange = oldRange;
                    boxCollider.isTrigger = false;
                    rb.useGravity = true;
                    aim = null;
                    rb.AddForce(Vector3.down * 30000, ForceMode.Impulse);
                    carryingObject = null;
                    onLand = null;
                    controller.thirdCamera.destFov = oldFov;
                    controller.thirdCamera.fakeScroll = 0.1f;
                    onLand += () =>
                    {
                        controller.thirdCamera.shake(Random.Range(2f, 3f));
                        var ef = EffectType.SpreadingDirtEffect.summonEffectDirectly(this.getEntityBoxColliderPos());
                        foreach (var e in Utils.getAllEntities())
                        {
                            if (e.entityGroup == entityGroup) continue;
                            if (Vector3.Distance(e.getEntityBoxColliderPos(), GetComponent<BoxCollider>().bounds.center) <= 40)
                            {
                                e.rb.AddForce(((e.getEntityBoxColliderPos() - transform.position).normalized + Vector3.up) * (2 / Vector3.Distance(e.getEntityBoxColliderPos(), transform.position)) * 45000, ForceMode.Impulse);
                                e.setHitpoint(e.hitpoint - 30);
                                EffectType.HurtSpreadingBloodEffect.summonEffectDirectly(e.getEntityBoxColliderPos());
                            }
                        }
                        onLand = null;
                    };
                });
            });
        }
    }
}
