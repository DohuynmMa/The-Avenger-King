using DG.Tweening.Core.Easing;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts.Utils
{
    public static class Utils
    {
        /// <summary>
        /// 当前场景名称
        /// </summary>
        /// <returns></returns>
        public static string scene()
        {
            return SceneManager.GetActiveScene().name;
        }
        /// <summary>
        /// 得到实体碰撞体中心
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static Vector3 getEntityBoxColliderPos(this Entity entity)
        {
            if (entity == null) return Vector3.zero;
            var colliderPos2 = entity.boxCollider.bounds.center;
            var currentPos = new Vector3(colliderPos2.x, colliderPos2.y, entity.transform.position.z);
            return currentPos;
        }
        /// <summary>
        /// 得到实体之间的距离
        /// </summary>
        /// <param name="e1"></param>
        /// <param name="e2"></param>
        /// <returns></returns>
        public static float getTheDistanceBetweenTwoEntities(this Entity e1,Entity e2)
        {
            return Vector3.Distance(e1.getEntityBoxColliderPos(), e2.getEntityBoxColliderPos());
        }
        /// <summary>
        /// 得到所有实体
        /// </summary>
        /// <returns></returns>
        public static List<Entity> getAllEntities()
        {
            var objs = GameObject.FindGameObjectsWithTag("Entity");
            List<Entity> entities = new List<Entity>();
            foreach (var obj in objs)
            {
                var e = obj.GetComponent<Entity>();
                if(e == null) continue;
                if(e.hitpoint <= 0) continue;
                entities.Add(e);
            }
            return entities;
        }
        public static List<Entity> getAllEntities(EntityGroup entityGroup)
        {
            List<Entity> entities = new List<Entity>();
            foreach (var e in getAllEntities())
            {
                if (e == null) continue;
                if (e.entityGroup != entityGroup) continue;
                entities.Add(e);
            }
            return entities;
        }
        /// <summary>
        /// 得到所有场景物体
        /// </summary>
        /// <returns></returns>
        public static List<WorldObject> getAllWorldObjects()
        {
            var objs = GameObject.FindGameObjectsWithTag("Object");
            List<WorldObject> os = new List<WorldObject>();
            foreach(var o in objs)
            {
                if(o.GetComponent<WorldObject>() == null || o == null) continue;
                os.Add(o.GetComponent<WorldObject>());
            }
            return os;
        }
        /// <summary>
        /// 通过type找到实体预制体
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Entity findEntityPrefabByType(EntityType type)
        {
            var rm = ResourceManager.Instance;
            foreach (var entity in rm.entities)
            {
                if (entity.entityType == type) return entity;
            }
            return null;
        }
        public static Entity summonEntityDirectly(this EntityType type,Vector3 pos,EntityGroup group = EntityGroup.Enemy)
        {
            var prefab = findEntityPrefabByType(type);
            if(prefab == null) return null;
            var entity = GameObject.Instantiate(prefab,pos,Quaternion.identity);
            entity.entityGroup = group;
            return entity;
        }
        /// <summary>
        /// 通过type找到子弹预制体
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Bullet findBulletPrefabByType(BulletType type)
        {
            var rm = ResourceManager.Instance;
            foreach (var b in rm.bullets)
            {
                if (b.bulletType == type) return b;
            }
            return null;
        }
        /// <summary>
        /// 通过type找到特效预制体
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Effect findEffectPrefabByType(EffectType type)
        {
            var rm = ResourceManager.Instance;
            foreach (var b in rm.effects)
            {
                if (b.effectType == type) return b;
            }
            return null;
        }
        public static Effect summonEffectDirectly(this EffectType type, Vector3 pos)
        {
            var e = GameObject.Instantiate(findEffectPrefabByType(type), pos, Quaternion.identity).GetComponent<Effect>();
            return e;
        }
        /// <summary>
        /// 通过type找到物体预制体
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static WorldObject findObjectPrefabByType(ObjectType type)
        {
            var rm = ResourceManager.Instance;
            foreach (var b in rm.objects)
            {
                if (b.objectType == type) return b;
            }
            return null;
        }
        public static WorldObject summonObjectDirectly(this ObjectType type, Vector3 pos)
        {
            var e = GameObject.Instantiate(findObjectPrefabByType(type), pos, Quaternion.identity).GetComponent<WorldObject>();
            return e;
        }
        /// <summary>
        /// 获得物体的子物体
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static List<GameObject> GetAllChildren(this Transform parent)
        {
            List<GameObject> childs = new List<GameObject> ();
            foreach (Transform child in parent)
            {
                childs.Add(child.gameObject);
                childs.AddRange(GetAllChildren(child));
            }
            return childs;
        }
        public static T random<T>() where T : Enum
        {
            var values = typeof(T).GetEnumValues();
            return (T)values.random();
        }
        public static object random(this Array array)
        {
            var index = UnityEngine.Random.Range(0, array.Length);
            return array.GetValue(index);
        }
        public static T random<T>(this T[] array)
        {
            var index = UnityEngine.Random.Range(0, array.Length);
            return array[index];
        }
    }
}

