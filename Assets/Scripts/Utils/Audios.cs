using System;
using UnityEngine;
public enum Musics
{
    主菜单BGM = 0,
    游戏BGM = 1,
}

public enum Voices
{
    
}

public enum Sounds
{
    none = 0,
    枪击 = 1,
    砍肉 = 2,
    脚步 = 3,
    落地 = 4,
    防御塔爆炸 = 5,
    石头爆炸 = 6,
    挥拳 = 7,
    巨人砸地 = 8,
    狂暴药水 = 9,
    糯米汁 = 10,
    按钮选中 = 11,
    按钮点击 = 12,
    国王升级 = 13
}

public static class AudioHelper
{
    public static T random<T>() where T : Enum
    {
        var values = typeof(T).GetEnumValues();
        return (T) values.random();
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
    public static void play(this Musics sound, bool loop)
    {
        var id = Convert.ToInt32(sound);
        SoundsManager.playMusic(id, loop);
    }
    public static SoundAudioSource play(this Sounds sound, Vector3 playPos)
    {
        var id = Convert.ToInt32(sound);
        return SoundsManager.playSounds(id,playPos);
    }
    public static SoundAudioSource play(this Sounds sound,Vector3 playPos, float time)
    {
        var id = Convert.ToInt32(sound);
        return SoundsManager.playSounds(id, playPos, time);
    }
    public static SoundAudioSource play(this Sounds sound, Vector3 playPos,float time,float speed)
    {
        var id = Convert.ToInt32(sound);
        return SoundsManager.playSounds(id, playPos, time, speed);
    }
    public static SoundAudioSource playWithPitch(this Sounds sound, Vector3 playPos, float pitch,float volume)
    {
        var id = Convert.ToInt32(sound);
        return SoundsManager.playSoundsWithPitch(id, playPos, pitch, volume);
    }
    public static SoundAudioSource playWithPitch(this Sounds sound, Vector3 playPos,float pitch)
    {
        var id = Convert.ToInt32(sound);
        return SoundsManager.playSoundsWithPitch(id, playPos,pitch);
    }
    public static SoundAudioSource playWithPitch(this Sounds sound,Vector3 playPos)
    {
        var id = Convert.ToInt32(sound);
        return SoundsManager.playSoundsWithPitch(id, playPos);
    }
}
