using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public static MainMenuUI Instance { get; private set; }
    public GameObject mainMenu;
    public GameObject settingsUI;
    public GameObject aboutUI;
    public GameObject helpUI;
    public GameObject uiBg;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Cursor.visible = true;
    }
    public void gameStart()
    {
        SoundsManager.stopMusic();
        var ºÚÄ» = DontRemove.Instance.ºÚÄ»;
        ºÚÄ».gameObject.SetActive(true);
        ºÚÄ».UI_FadeIn_Event();
        ºÚÄ».onFadeInOrFadeOut += () =>
        {
            SceneManager.LoadSceneAsync("InGame");
            DOVirtual.DelayedCall(2f, () =>
            {
                Musics.ÓÎÏ·BGM.play(true);
                ºÚÄ».UI_FadeOut_Event();
            });
        };
    }
    public void openSettings()
    {
        settingsUI?.SetActive(true);
        uiBg?.SetActive(true);
        MainMenuSettingUI.Instance.onOpen();
    }
    private void closeSettings()
    {
        settingsUI?.SetActive(false);
        MainMenuSettingUI.Instance.onClose();
    }
    public void openAbout()
    {
        aboutUI?.SetActive(true);
        uiBg?.SetActive(true);
    }
    private void closeAbout()
    {
        aboutUI?.SetActive(false);
    }
    public void openTutorial()
    {
        helpUI?.SetActive(true);
        uiBg?.SetActive(true);
    }
    private void closeTutorial()
    {
        helpUI?.SetActive(false);
    }
    public void backToMainMenu()
    {
        closeAbout();
        closeSettings();
        closeTutorial();
        uiBg?.SetActive(false);
    }
    public static void openURL(string url)
    {
        Application.OpenURL(url);
    }
    public static void quit()
    {
        Application.Quit();
    }
}
