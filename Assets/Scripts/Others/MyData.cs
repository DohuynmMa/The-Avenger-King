using System.Collections.Generic;

[System.Serializable]
public class MyData
{
    [FloatRange(0f, 1f)]
    public float musicVolume = 1; //音乐音量
    [FloatRange(0f, 1f)]
    public float soundVolume = 1; //音效音量

    public float maxScore = 0;//最高分数
}
