using Assets.Scripts.Utils;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public KingEntity kingEntity;
    public List<EntityType> entityTypes;
    public int summonedEnemyCount = 0;
    public int killedEnemyCount = 0;
    public int currentEnemyCount = 0;
    public int kingLevel = 0;
    public float summonEnemyDuration = 5;
    private float summonEnemyTimer = 0;
    private float gameTime = 0;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        gameStart();
    }
    public void gameOver()
    {
        foreach (var e in Utils.getAllEntities())
        {
            e.entityDie();
        }
        if (killedEnemyCount * 10 > DataManager.Instance.data.maxScore)
        {
            DataManager.Instance.data.maxScore = killedEnemyCount * 10;
            DataManager.Instance.savePlayerData();
        }
        InGameUI.Instance.loseUIScore.text = "你的分数 " + InGameUI.Instance.scoreTxt.text + "\n最高分数 " + DataManager.Instance.data.maxScore;
        InGameUI.Instance.loseUI.SetActive(true);
    }
    private void Update()
    {
        gameTime += Time.deltaTime;
        avoidEntityAndObjectOutOfTheArena();
        summonEnemyUpdate();
    }
    private void gameStart()
    {
        gameTime = 0;
        killedEnemyCount = 0;
        summonedEnemyCount = 0;
        currentEnemyCount = 0;
        kingLevel = 0;
        Cursor.visible = false;
        Physics.gravity *= kingEntity.rb.drag * 1.6f;
        InGameUI.Instance.drag = kingEntity.rb.drag;
        InGameUI.Instance.updateScore();
        InGameUI.Instance.updateLevel();
        InGameUI.Instance.updateHpBar();
        entityTypes.Add(EntityType.Skeleton);
    }
    private void avoidEntityAndObjectOutOfTheArena()
    {
        foreach (var e in Utils.getAllEntities())
        {
            if (e.transform.position.y <= -0.1f && !e.onGround)
            {
                e.transform.position = new Vector3(e.transform.position.x, 0, e.transform.position.z);
            }
        }
        foreach (var o in Utils.getAllWorldObjects())
        {
            if (o.transform.position.y <= -0.1f && !o.onGround)
            {
                o.transform.position = new Vector3(o.transform.position.x, 0, o.transform.position.z);
            }
        }
    }
    private void summonEnemyUpdate()
    {
        summonEnemyTimer += Time.deltaTime;
        if(summonEnemyTimer > summonEnemyDuration && currentEnemyCount <= 10 + Mathf.Floor(gameTime / 10f))
        {
            summonEnemyTimer = 0;
            summonRandomEnemy();
        }
        //Update Difficult
        switch(Mathf.Floor(gameTime / 10f))
        {
            case 1:
                if (!entityTypes.Contains(EntityType.Goblin)) entityTypes.Add(EntityType.Goblin);
                break;
            case 3:
                if (!entityTypes.Contains(EntityType.Bowler)) entityTypes.Add(EntityType.Bowler);
                break;
            case 6:
                if (!entityTypes.Contains(EntityType.Giant)) entityTypes.Add(EntityType.Giant);
                break;
        }
    }
    private void summonRandomEnemy()
    {
        var randomType = entityTypes.ToArray().random();
        var summonPos = new Vector3(Random.Range(-60f, 61f), Random.Range(70f, 101f), Random.Range(-100f, 101f));
        var entity = randomType.summonEntityDirectly(summonPos);
        if(entity != null)
        {
            summonedEnemyCount++;
            currentEnemyCount++;
        }
        setEnemyWithDifficult(entity);
    }
    private void setEnemyWithDifficult(Entity entity)
    {
        entity.maxHitpoint *= 1f + Mathf.Floor(gameTime / 10f) / 10f;
        entity.hitpoint = entity.maxHitpoint;
    }
    public void summonRandomBuffObject(Vector3 pos)
    {
        ObjectType objType = ObjectType.Rage;
        if(Random.Range(0,2) == 1)
        {
            objType = ObjectType.Rage;
        }
        else
        {
            objType = ObjectType.NurlMeWater;
        }
        objType.summonObjectDirectly(pos);
    }
    public void pasue()
    {
        Time.timeScale = 0;
    }
    public void resume()
    {
        Time.timeScale = 1f;
    }
    public void kingUpgrade()
    {
        kingLevel++;
        kingEntity.attackRange *= 1.1f;
        kingEntity.maxHitpoint *= 1.1f;
        kingEntity.meleeDamage *= 1.1f;
        kingEntity.bulletDamage *= 1.1f;
        Sounds.国王升级.play(kingEntity.getEntityBoxColliderPos());
        EffectType.LevelupEffect.summonEffectDirectly(kingEntity.getEntityBoxColliderPos());
        kingEntity.hitpoint = kingEntity.maxHitpoint;
    }
}

