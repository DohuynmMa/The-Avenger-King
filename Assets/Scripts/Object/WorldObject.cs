using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;
public enum ObjectType
{
    Tree,
    KingTower,
    Rage,
    NurlMeWater
}
public class WorldObject : MonoBehaviour
{
    public Rigidbody rb;
    public BoxCollider bc;
    public ObjectType objectType;
    public bool canBeCarriedOrThrew = false;
    public bool isBeingCarried = false;
    public bool isFlying = false;
    public Transform carryingPoint;
    public Entity thrower;
    public float carryingPosOffsetX;
    public float carryingPosOffsetY;

    public bool onGround = false;
    public Action onLand;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bc = GetComponent<BoxCollider>();
    }
    public virtual void Update()
    {
        if (canBeCarriedOrThrew)
        {
            if (isBeingCarried && carryingPoint != null)
            {
                rb.isKinematic = true;
                var acPos = carryingPoint.position;
                acPos.x += carryingPosOffsetX;
                acPos.y += carryingPosOffsetY;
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
    public virtual void onThrowEnded()
    {
        isFlying = false;
        thrower = null;
        carryingPoint = null;
    }
    public virtual void OnCollisionStay(Collision collision)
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
    public virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onLand?.Invoke();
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
                    onLand?.Invoke();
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
                    onLand?.Invoke();
                    onGround = true;
                    return;
                }
            }
        }
    }
    public virtual void OnCollisionExit(Collision collision)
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
}
