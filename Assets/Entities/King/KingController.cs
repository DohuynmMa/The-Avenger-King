using Assets.Scripts.Utils;
using Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public enum KingState
{
    Disabled,
    Idle,
    Attacking_Pistol,
}

public class KingController : MonoBehaviour
{
    Animator anim;
    Rigidbody rb;
    KingEntity kingEntity;
    private bool isPausing = false;

    public PlayerController playerController;
    public float fixedSpeed = 10f;
    public KingCameraController thirdCamera;
    public KingState kingState = KingState.Disabled;

    public float pistolComboCooldown = 5f;
    private float pistolComboCooldownTimer = 0;
    private float pistolMeleeComboCooldownTimer = 0;
    public int pistolComboTemp = 0;
    public int pistolMeleeComboTemp = 0;

    public int itemTemp = 0;// 0:none 1:pistol

    private void Start()
    {
        transitionToIdle();
        if (thirdCamera == null) return;
        thirdCamera.thirdCamera.m_Lens.FieldOfView = 40f;
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        kingEntity = GetComponent<KingEntity>();
        playerController = new PlayerController();
    }
    private void OnEnable()
    {
        playerController.Keyboard.Enable();
        playerController.Keyboard.ChangeItem.started += onItemChange;
        playerController.Keyboard.Fire.started += onFire;
        playerController.Keyboard.Melee.started += onMelee;
        playerController.Keyboard.CarryOrThrowObject.started += onCarryOrThrowTower;
    }
    private void OnDisable()
    {
        playerController.Keyboard.Disable();
    }
    private void Update()
    {
        switch (kingState)
        {
            case KingState.Disabled:
                disabledUpdate();
                break;
            case KingState.Idle:
                idleUpdate();
                break;
            case KingState.Attacking_Pistol:
                attacking_pistolUpdate();
                break;
        }
    }
    private void transitionToDisabled()
    {
        kingState = KingState.Disabled;
        kingEntity.leftPistol.SetActive(false);
        kingEntity.rightPistol.SetActive(false);
        kingEntity.attackRange = 0;
    }
    private void transitionToIdle()
    {
        kingState = KingState.Idle;
        kingEntity.leftPistol.SetActive(false);
        kingEntity.rightPistol.SetActive(false);
        kingEntity.attackRange = 0;
    }
    private void transitionToAttacking_Pistol()
    {
        kingState = KingState.Attacking_Pistol;
        kingEntity.leftPistol.SetActive(true);
        kingEntity.rightPistol.SetActive(true);
    }
    private void disabledUpdate()
    {

    }
    private void idleUpdate()
    {
        getIdleInput();
    }
    private void attacking_pistolUpdate()
    {
        getIdleInput();
        pistolComboCooldownTimer += Time.deltaTime;
        pistolMeleeComboCooldownTimer += Time.deltaTime;
        if (pistolComboCooldownTimer >= pistolComboCooldown)
        {
            pistolComboTemp = 0;
            pistolComboCooldownTimer = 0;
        }
        if(pistolMeleeComboCooldownTimer >= pistolComboCooldown)
        {
            pistolMeleeComboTemp = 0;
            pistolMeleeComboCooldownTimer = 0;
        }
    }
    private void getIdleInput()
    {
        getMoveInput();
        getJumpInput();
        getRollInput();
        getChangeItemInput();
    }
    private void getChangeItemInput()
    {

    }
    private void getMoveInput()
    {
        if (!kingEntity.onGround && !kingEntity.isJumping() && kingEntity.carryingObject != null || kingEntity.hitpoint <= 0)
        {
            kingEntity.anim.SetBool("moving", false);
            return;
        }
        kingEntity.move();
    }
    private void getJumpInput()
    {
        if (kingEntity.hitpoint <= 0) return;
        var jumpVec = playerController.Keyboard.Jump.ReadValue<Vector3>();
        if (jumpVec != Vector3.zero && !kingEntity.isJumping() && !kingEntity.isStartingToAttack())
        {
            if (!kingEntity.onGround && kingEntity.carryingObject != null)
            {
                kingEntity.anim.SetBool("jumping", false);
                return;
            }
            rb.AddForce(jumpVec * 3000, ForceMode.Impulse);
        }
        anim.SetBool("jumping", jumpVec != Vector3.zero);
    }
    private void getRollInput()
    {
        if (kingEntity.carryingObject != null || kingEntity.hitpoint <= 0) return;
        var pressedRolling = playerController.Keyboard.Roll.ReadValue<Vector3>() != Vector3.zero;
        if (pressedRolling && !kingEntity.isRolling() && !kingEntity.isAttacking() && !kingEntity.isStartingToAttack())
        {
            rb.AddForce(transform.rotation * Vector3.forward * fixedSpeed * 2.5f * Time.deltaTime, ForceMode.Impulse);
            anim.SetBool("rolling", true);
        }
        else
        {
            anim.SetBool("rolling", false);
        }
    }
    private void onItemChange(InputAction.CallbackContext Obj)
    {
        itemTemp++;
        if (itemTemp > 1)
        {
            itemTemp = 0;
        }
        switch (itemTemp)
        {
            case 0:
                transitionToIdle();
                break;
             case 1:
                transitionToAttacking_Pistol();
                break;
        }
    }
    private void onFire(InputAction.CallbackContext Obj)
    {
        if (kingState != KingState.Attacking_Pistol || kingEntity.isAttacking() || kingEntity.isRolling() || kingEntity.carryingObject != null || kingEntity.hitpoint <= 0)
        {
            return;
        }
        pistolComboTemp++;
        if (pistolComboTemp > 4) pistolComboTemp = 1;
        kingEntity.aim = kingEntity.findTheClosestAim();
        anim.SetTrigger("attack");
        anim.SetInteger("pistol attacking temp", pistolComboTemp);
        pistolComboCooldownTimer = 0;
        kingEntity.attackRange = 30;
    }
    private void onMelee(InputAction.CallbackContext Obj)
    {
        if (kingState != KingState.Attacking_Pistol || kingEntity.isAttacking() || kingEntity.isRolling() || kingEntity.carryingObject != null || kingEntity.hitpoint <= 0)
        {
            return;
        }
        pistolMeleeComboTemp++;
        if (pistolMeleeComboTemp > 3) pistolMeleeComboTemp = 1;
        kingEntity.aim = kingEntity.findTheClosestAim();
        anim.SetTrigger("attack");
        anim.SetInteger("pistol melee attack temp", pistolMeleeComboTemp);
        pistolMeleeComboCooldownTimer = 0;
        kingEntity.attackRange = 5;
    }
    private void onCarryOrThrowTower(InputAction.CallbackContext Obj)
    {
        if (kingEntity.isAttacking() || kingEntity.isRolling())
        {
            return;
        }
        if (kingEntity.isCarryingObject)
        {
            kingEntity.throwCarryingObject();
        }
        else
        {
            kingEntity.carryObject();
        }
    }
}
