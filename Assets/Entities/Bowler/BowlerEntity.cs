using Assets.Scripts.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowlerEntity : CharacterEntity
{
    public GameObject rock;
    public override bool isAttacking()
    {
        if (anim == null)
        {
            print("anim = null");
            return false;
        }
        return anim.GetCurrentAnimatorStateInfo(0).IsName("Attacking");
    }
    public override void shoot()
    {
        if(isHurting()) return;
        var bulletPrefab = Utils.findBulletPrefabByType(shootingBulletType);
        var bullet = Instantiate(bulletPrefab);
        var accuratePos = rock.transform.position;
        var direction = aim.getEntityBoxColliderPos() - this.getEntityBoxColliderPos();
        if (direction == Vector3.zero) return;
        var tRot = Quaternion.LookRotation(direction);
        bullet.transform.position = accuratePos;
        bullet.rb.AddForce(tRot * Vector3.forward * 5000, ForceMode.Acceleration);
        bullet.shooter = this;
        rock.SetActive(false);
    }
    private void remakeRock()
    {
        rock.SetActive(true);
    }
}
