using Assets.Scripts.Utils;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Unity.VisualScripting.Member;

public class SoundsManager : MonoBehaviour
{
    [Header("Will Load")]
    private List<AudioClip> bgms;
    private List<AudioClip> sounds;
    public SoundAudioSource soundSourcePrefab;
    public static SoundsManager Instance { get; private set; }
    private static SoundAudioSource soundSourcePrefabStatic;
    private static Transform t;
    public static List<SoundAudioSource> spawnedSoundAudioSourceList = new List<SoundAudioSource>();
    private float musicTime = 0;
    private AudioSource musicSource;
    void Awake()
    {
        musicSource = GetComponent<AudioSource>();
        t = transform;
        soundSourcePrefabStatic = soundSourcePrefab;
    }
    void Start()
    {
        sync();
        Instance = this;
        updateSettingVolume();
        Musics.主菜单BGM.play(true);
    }
    private static SoundAudioSource spawnNewSoundAudioSource(float pitch, Vector3 spawnPos)
    {
        var s = Instantiate(soundSourcePrefabStatic, spawnPos, Quaternion.identity);
        s.transform.SetParent(t);
        s.source.loop = false;
        var is3D = spawnPos != Camera.main.transform.position;
        s.source.spatialBlend = is3D ? 1f : 0;
        s.source.pitch = pitch;
        spawnedSoundAudioSourceList.Add(s);
        return s;
    }
    /// <summary>
    /// 设置音效音量
    /// </summary>
    /// <param name="volume">音量大小 (范围0-1)</param>
    public static void setSoundVolume(float volume)
    {
        foreach (var s in spawnedSoundAudioSourceList)
        {
            s.source.volume = volume;
        }
        DataManager.Instance.data.soundVolume = volume;
    }
    /// <summary>
    /// 设置音乐音量
    /// </summary>
    /// <param name="volume">音量大小 (范围0-1)</param>
    public static void setMusicVolume(float volume)
    {
        Instance.musicSource.volume = volume;
        DataManager.Instance.data.musicVolume = volume;
    }
    public static void stopMusic()
    {
        Instance.musicSource.Stop();
    }
    public static void pauseMusic()
    {
        Instance.musicTime = Instance.musicSource.time;
        Instance.musicSource.Stop();
    }
    public static void resumeMusic()
    {
        Instance.musicSource.time = Instance.musicTime;
        Instance.musicSource.Play();
    }
    public static void playMusic(int id, bool loop,float speed)
    {
        var music = Instance.bgms[id];
        Instance.musicTime = 0;
        Instance.musicSource.clip = music;
        Instance.musicSource.loop = loop;
        Instance.musicSource.pitch = 1.0f + (speed - 1.0f) * 0.5f;
        Instance.musicSource.Play();
    }
    public static void playMusic(int id, bool loop)
    {
        var music = Instance.bgms[id];
        Instance.musicTime = 0;
        Instance.musicSource.clip = music;
        Instance.musicSource.loop = loop;
        Instance.musicSource.Play();
    }
    public static void playSounds(int id)
    {
        var music = Instance.sounds[id];
        var soundSource = spawnNewSoundAudioSource(1, Camera.main.transform.position);
        soundSource.source.volume = DataManager.Instance.data.soundVolume;
        soundSource.playSounds(music);
    }
    public static SoundAudioSource playSounds(int id,Vector3 playPos)
    {
        var music = Instance.sounds[id];
        var soundSource = spawnNewSoundAudioSource(1, playPos);
        soundSource.source.volume = DataManager.Instance.data.soundVolume;
        soundSource.playSounds(music);
        return soundSource;
    }
    public static SoundAudioSource playSounds(int id, Vector3 playPos,float volume)//调整音量
    {
        var music = Instance.sounds[id];
        var soundSource = spawnNewSoundAudioSource(1, playPos);
        soundSource.source.volume = volume * DataManager.Instance.data.soundVolume;
        soundSource.playSounds(music);
        return soundSource;
    }
    public static SoundAudioSource playSounds(int id, Vector3 playPos,float volume, float speed)
    {
        var music = Instance.sounds[id];
        var soundSource = spawnNewSoundAudioSource(speed, playPos);
        soundSource.source.volume = volume * DataManager.Instance.data.soundVolume;
        soundSource.playSounds(music);
        return soundSource;
    }
    public static SoundAudioSource playSoundsWithPitch(int id, Vector3 playPos)
    {
        return playSoundsWithPitch(id, playPos, UnityEngine.Random.Range(0.75f, 1.25f));
    }
    public static SoundAudioSource playSoundsWithPitch(int id, Vector3 playPos,float pitch)
    {
        AudioClip music = Instance.sounds[id];
        var source = spawnNewSoundAudioSource(pitch, playPos);
        source.transform.position = playPos;
        source.source.volume = DataManager.Instance.data.soundVolume;
        source.playSounds(music);
        return source;
    }
    public static SoundAudioSource playSoundsWithPitch(int id, Vector3 playPos,float pitch,float volume)
    {
        AudioClip music = Instance.sounds[id];
        var source = spawnNewSoundAudioSource(pitch, playPos);
        source.transform.position = playPos;
        source.source.volume = volume * DataManager.Instance.data.soundVolume;
        source.playSounds(music);
        return source;
    }
    private void sync()
    {
        var rm = ResourceManager.Instance;
        bgms = rm.musics;
        sounds = rm.sounds;
    }
    private void updateSettingVolume()
    {
        DataManager.Instance.loadPlayerData();
        var data = DataManager.Instance.data;

        setMusicVolume(data.musicVolume);
        setSoundVolume(data.soundVolume);
    }
}
