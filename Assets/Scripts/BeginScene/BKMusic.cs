using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BKMusic : MonoBehaviour
{
    private static BKMusic instance;
    public static BKMusic Instance => instance;
    private AudioSource  musicAudioSource;

    public void Awake()
    {
        instance = this;
        musicAudioSource = GetComponent<AudioSource>();
        MusicData data = GameDataMgr.Instance.musicData;
        musicAudioSource.mute=!data.isPlaySound;
        musicAudioSource.volume = data.musicVolume;
    }

    //开关背景音乐方法
    public void SetIsPlayMusic(bool isPlaySound)
    {
        musicAudioSource.mute = !isPlaySound;
        
    }

    //设置音量大小方法
    public void SetMusicVolume(float volume)
    {
        musicAudioSource.volume = volume;
    }
}
