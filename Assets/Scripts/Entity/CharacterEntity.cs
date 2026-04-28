using Assets.Scripts.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterEntity : Entity
{
    public float moveSpeed = 1;
    public virtual void move()
    {
        if (anim.GetBool("Attacking") || isAttacking()) return;
        rb?.AddForce(transform.rotation * Vector3.forward * 10000 * Time.deltaTime * moveSpeed, ForceMode.Acceleration);
    }
    public override void think()
    {
        base.think();
        if(canMove())
        {
            move();
        }
    }
}
