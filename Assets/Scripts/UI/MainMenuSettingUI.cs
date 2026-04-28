using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuSettingUI : MonoBehaviour
{
    public static MainMenuSettingUI Instance { get; private set; }
    public Scrollbar musicVolumeBar;
    public Scrollbar soundVolumeBar;
    private void Awake()
    {
        Instance = this;
    }
    public void setMusicVolume()
    {
        float volume = musicVolumeBar.value;
        SoundsManager.setMusicVolume(volume);
    }
    public void setSoundVolume()
    {
        float volume = soundVolumeBar.value;
        SoundsManager.setSoundVolume(volume);
    }
    public void onOpen()
    {
        DataManager.Instance.loadPlayerData();
        musicVolumeBar.value = DataManager.Instance.data.musicVolume;
        soundVolumeBar.value = DataManager.Instance.data.soundVolume;
        setMusicVolume();
        setSoundVolume();
    }
    public void onClose()
    {
        DataManager.Instance.savePlayerData();
    }
}
