using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using DG.Tweening;
using Assets.Scripts.Utils;
public enum BuffType
{
    None = 0,
    NurlMe,
    Rage,
}
public class BuffManager : MonoBehaviour
{
    private Dictionary<BuffType, Coroutine> buffCoroutines = new Dictionary<BuffType, Coroutine>();
    public Effect followingEffect;
    public static BuffManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        if(followingEffect != null)followingEffect.transform.position = GameManager.Instance.kingEntity.getEntityBoxColliderPos();
    }
    public void addBuff(Entity addEntity,float buffTime,BuffType buffType)//给实体添加指定BUFF
    {
        var buff = new Buff(buffType, buffTime,addEntity.GetInstanceID());
        if(hasBuff(addEntity, buffType))
        {
            if (buffCoroutines.TryGetValue(buff.type, out Coroutine existingCoroutine))
            {
                StopCoroutine(existingCoroutine);
                buffCoroutines.Remove(buff.type);
            }
            removeBuff(addEntity, buffType);
        }
        addEntity.buffList.Add(buff);

        buffStart(addEntity, buff);

        Coroutine newCoroutine = StartCoroutine(waitBuffEnd(addEntity, buff));
        buffCoroutines[buff.type] = newCoroutine;
    }
    public void removeBuff(Entity removeEntity, BuffType buffType)//删除实体指定BUFF
    {
        for (int i = removeEntity.buffList.Count - 1; i >= 0; i--)
        {
            var buff = removeEntity.buffList[i];
            if (buff.type == buffType)
            {
                removeEntity.buffList.Remove(buff);
                buffEnd(removeEntity, buff.type);
                return;
            }
        }
    }
    //清理实体全部BUFF
    public void clearBuff(Entity clearEntity)
    {
        for (int i = clearEntity.buffList.Count - 1; i >= 0; i--)
        {
            var buff = clearEntity.buffList[i];
            buffEnd(clearEntity, buff.type);
            clearEntity.buffList.Remove(buff);
        }
    }
    //是否有buff (Type)
    public bool hasBuff(Entity hasEntity,BuffType buffType)
    {
        foreach (var buff in hasEntity.buffList)
        {
            if (buff.type == buffType)
            {
                return true;
            }
        }
        return false;
    }
    //寻找buff
    public Buff findBuff(Entity entity,BuffType buffType)
    {
        foreach (var buff in entity.buffList)
        {
            if (buff.type == buffType)
            {
                return buff;
            }
        }
        return null;
    }

    //等待buff结束
    public IEnumerator<WaitForSeconds> waitBuffEnd(Entity entity,Buff buff)
    {
        yield return new WaitForSeconds(buff.buffDuration);
        removeBuff(entity,buff.type);
    }

    //buff每秒更新
    public IEnumerator<WaitForSeconds> buffUpdatePerSecond(Entity entity, Buff buff)
    {
        yield return new WaitForSeconds(1);
        if (hasBuff(entity,buff.type))
        {
            switch (buff.type)
            {
                case BuffType.Rage:
                    break;
                case BuffType.NurlMe:
                    break;
            }
            buff.buffDuration--;
            StartCoroutine(buffUpdatePerSecond(entity, buff));
        }
    }
    //buff结束时执行的代码
    public void buffEnd(Entity entity, BuffType type)
    {
        followingEffect = null;
        InGameUI.Instance.currentBuffEffectUI.sprite = null;
        InGameUI.Instance.currentBuffEffectUI.gameObject.SetActive(false);
        switch (type)
        {
            case BuffType.NurlMe:
                entityTas(entity, 1f / 1.5f);
                changeDamage(entity, 1f / 10000f);
                changeRange(entity, 1f / 1.3f);
                break;
            case BuffType.Rage:
                entityTas(entity, 0.2f);
                break;
        }
    }
    //buff开始时执行的代码
    private void buffStart(Entity entity , Buff buff)
    {
        InGameUI.Instance.currentBuffEffectUI.gameObject.SetActive(true);
        switch (buff.type)
        {
            case BuffType.NurlMe:
                Sounds.糯米汁.playWithPitch(Camera.main.transform.position);
                entityTas(entity, 1.5f);
                changeDamage(entity, 10000f);
                changeRange(entity, 1.3f);
                entity.hitpoint = entity.maxHitpoint;
                InGameUI.Instance.currentBuffEffectUI.sprite = InGameUI.Instance.currentBuffEffectUISprites[1];
                followingEffect = EffectType.NurlMeBuffEffect.summonEffectDirectly(Vector3.zero);
                break;
            case BuffType.Rage:
                Sounds.狂暴药水.playWithPitch(Camera.main.transform.position);
                entityTas(entity, 5f);
                InGameUI.Instance.currentBuffEffectUI.sprite = InGameUI.Instance.currentBuffEffectUISprites[0];
                followingEffect = EffectType.RageBuffEffect.summonEffectDirectly(Vector3.zero);
                break;
        }
        StartCoroutine(buffUpdatePerSecond(entity, buff));
    }

    private void entityTas(Entity entity,float time)//实体加减速(倍率)
    {
        if (entity == null) return;
        if(entity.GetComponent<CharacterEntity>() != null)
        {
            var character = entity.GetComponent<CharacterEntity>();
            character.moveSpeed *= time;
        }
        if (entity.anim != null)
        {
            entity.anim.speed *= time;
        }
    }
    private void changeMaxHitpoint(Entity entity,float time)//更改实体最高血量和现有血量(倍率)
    {
        entity.maxHitpoint *= time;
        entity.hitpoint *= time;
    }
    private void changeDamage(Entity entity,float time)//更改实体伤害(倍率)
    {
        entity.meleeDamage *= time;
        entity.bulletDamage *= time;
    }
    private void changeRange(Entity entity,float time)//更改实体攻击距离(倍率)
    {
        entity.attackRange *= time;
    }
}
