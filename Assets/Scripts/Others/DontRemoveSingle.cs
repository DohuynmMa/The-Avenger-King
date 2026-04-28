using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontRemoveSingle : MonoBehaviour
{
    private void Awake()
    {
        // 防止场景切换时对象被销毁
        DontDestroyOnLoad(gameObject);
    }
}
