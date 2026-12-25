using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataMgr 
{
    private static GameDataMgr instance=new GameDataMgr();
    public static GameDataMgr Instance => instance;
    //音乐数据
    public MusicData musicData;
    //角色数据
    public List<RoleInfo>roleInfos;
    //玩家数据
    public PlayerData playerData;
    //怪物数据
    public List<MonsterData> monsterData;
    //选择角色数据
    public RoleInfo choseRoleInfo;
    //场景数据
    public List<SceneData> sceneDataList;
    //塔数据
    public List<TowerData> towerDataList;
    private  GameDataMgr()
    {
        musicData=JsonMgr.Instance.LoadData<MusicData>("MusicData");
        roleInfos=JsonMgr.Instance.LoadData<List<RoleInfo>>("RoleInfo");
        playerData=JsonMgr.Instance.LoadData<PlayerData>("PlayerData");
        sceneDataList=JsonMgr.Instance.LoadData<List<SceneData>>("SceneInfo");
        monsterData=JsonMgr.Instance.LoadData<List<MonsterData>>("MonsterInfo");
        towerDataList=JsonMgr.Instance.LoadData<List<TowerData>>("TowerInfo");
    }

    public void SaveMusicData()
    {
        JsonMgr.Instance.SaveData(musicData,"MusicData");
    }

    public void SaveplayerData()
    {
        JsonMgr.Instance.SaveData(playerData, "PlayerData");
    }
    //播放音乐
    public void PlaySound(string soundPath )
    {
        //实例化空物体放置音频组件
        GameObject obj=new GameObject();
        AudioSource audioSource=obj.AddComponent<AudioSource>();
        AudioClip clip=Resources.Load<AudioClip>(soundPath);
        audioSource.clip=clip;
        audioSource.volume = musicData.soundVolume;
        audioSource.mute = !musicData.isPlaySound;
        audioSource.Play();
        
        //延迟删除
        GameObject.Destroy(obj,1f);
    }
    
}
