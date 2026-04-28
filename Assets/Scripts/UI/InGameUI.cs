using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InGameUI : MonoBehaviour
{
    public static InGameUI Instance { get; private set; }
    public GameManager gm { get => GameManager.Instance; }
    public Image hpBar;
    public Image levelBar;
    public TextMeshProUGUI levelTxt;
    public TextMeshProUGUI scoreTxt;
    public GameObject pasueUI;
    public GameObject loseUI;
    public TextMeshProUGUI loseUIScore;
    public Image currentBuffEffectUI;
    public List<Sprite> currentBuffEffectUISprites;
    public float drag;
    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (!pasueUI.activeSelf) gamePause();
            else gameResume();
        }
    }
    public void updateScore()
    {
        scoreTxt.text = (gm.killedEnemyCount * 10).ToString();
    }
    public void updateLevel()
    {
        var level = gm.kingLevel;
        levelTxt.text = level.ToString();
        levelBar.fillAmount = (gm.killedEnemyCount - gm.kingLevel * 10) / 10f;
        if(levelBar.fillAmount == 1)
        {
            gm.kingUpgrade();
            updateLevel();
        }
    }
    public void updateHpBar()
    {
        if (gm.kingEntity == null) return;
        hpBar.fillAmount = gm.kingEntity.hitpoint / gm.kingEntity.maxHitpoint;
    }
    public void gamePause()
    {
        pasueUI.SetActive(true);
        gm.pasue();
        SoundsManager.pauseMusic();
        Cursor.visible = true;
    }
    public void gameResume()
    {
        pasueUI.SetActive(false);
        gm.resume();
        SoundsManager.resumeMusic();
        Cursor.visible = false;
    }
    public void backToMainMenu()
    {
        gameResume();
        SoundsManager.stopMusic();
        Physics.gravity /= drag * 1.6f;
        var ºÚÄ» = DontRemove.Instance.ºÚÄ»;
        ºÚÄ».gameObject.SetActive(true);
        ºÚÄ».UI_FadeIn_Event();
        ºÚÄ».onFadeInOrFadeOut += () =>
        {
            SceneManager.LoadSceneAsync("GameMenu");
            DOVirtual.DelayedCall(2f, () =>
            {
                Musics.Ö÷²Ëµ¥BGM.play(true);
                ºÚÄ».UI_FadeOut_Event();
            });
        };
    }
    public void playSoundsRandomPitchByButton(int id)
    {
        SoundsManager.playSoundsWithPitch(id, Camera.main.transform.position);
    }
}
