using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public enum EffectType
{
    None,
    KingShootingLightEffect,
    FallingBulletEffect,
    BrokenRockEffect,
    HurtSpreadingBloodEffect,
    DieSpreadingBloodEffect,
    PistolBulletHitEffect,
    SpreadingDirtEffect,
    KingTowerLandEffect,
    RageBuffEffect,
    NurlMeBuffEffect,
    LevelupEffect
}
public class Effect : MonoBehaviour
{
    public EffectType effectType;
    public float lifeTime = 30f;
    public virtual void Start()
    {
        DOVirtual.DelayedCall(lifeTime, () =>
        {
            Destroy(gameObject);
        });
    }
}
