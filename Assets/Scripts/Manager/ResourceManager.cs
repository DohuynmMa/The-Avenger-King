using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public List<Entity> entities;
    public List<Bullet> bullets;
    public List<Effect> effects;
    public List<WorldObject> objects;
    public List<AudioClip> musics;
    public List<AudioClip> sounds;
}
