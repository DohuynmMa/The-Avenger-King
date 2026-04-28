using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonEntity : CharacterEntity
{
    public override bool isAttacking()
    {
        if (anim == null)
        {
            print("anim = null");
            return false;
        }
        return anim.GetCurrentAnimatorStateInfo(0).IsName("Attacking");
    }
}
