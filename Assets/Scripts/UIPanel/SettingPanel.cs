using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Toggle musicToggle;
    public Slider musicVolumeSlider;
    public Toggle soundToggle;
    public Slider soundVolumeSlider;
    public Button closePanel;
    
    public override void Init()
    {
        musicToggle.isOn=GameDataMgr.Instance.musicData.isPlayMusic;
        soundToggle.isOn=GameDataMgr.Instance.musicData.isPlaySound;
        musicVolumeSlider.value = GameDataMgr.Instance.musicData.musicVolume;
        soundVolumeSlider.value = GameDataMgr.Instance.musicData.soundVolume;

        closePanel.onClick.AddListener(() =>
        {
            //保存数据
            GameDataMgr.Instance.SaveMusicData();
            //隐藏面板
            UIManager.Instance.HidePanel<SettingPanel>(true);
        });
        musicToggle.onValueChanged.AddListener((isOn) =>
        {
            BKMusic.Instance.SetIsPlayMusic(isOn);
            GameDataMgr.Instance.musicData.isPlayMusic=isOn;
        });
        soundToggle.onValueChanged.AddListener((isOn) =>
        {
            GameDataMgr.Instance.musicData.isPlaySound=isOn;
        });
        musicVolumeSlider.onValueChanged.AddListener((volume) =>
        {
            BKMusic.Instance.SetMusicVolume(volume);
            GameDataMgr.Instance.musicData.musicVolume=volume;
        });
        soundVolumeSlider.onValueChanged.AddListener((volume) =>
        {
            GameDataMgr.Instance.musicData.soundVolume=volume;
        });
    }

   
}
