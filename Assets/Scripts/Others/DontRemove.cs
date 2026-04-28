using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Assets.Scripts.Utils;
public class DontRemove : MonoBehaviour
{
    public static DontRemove Instance { get; private set; }
    public UI_FadeInFadeOut ºÚÄ»;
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
}
