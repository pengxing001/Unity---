using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterPoint : MonoBehaviour
{
    //怪物有多少波
    public int maxWave;
    //每波怪物有多少只
    public int monsterNumOneWave;
    //当前怪物还有多少只没创建
    private int nowNum;
    //记录怪物id
    public List<int> monsterId;
    //记录当前波怪物id
    public int nowId;
    //单只怪物创建间隔时间
    public float createOffsetTime;
    //波与波的间隔时间
    public float delayTime;
    //第一波怪物创建时间
    public float firstDelayTime;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("CreateWave",firstDelayTime);
        GameLevelMgr.Instance.AddMonsterPoint(this);
        GameLevelMgr.Instance.UpdatgeMaxNum(maxWave);
    }

    private void CreateWave()
    {
        //获取怪物id
        nowId=monsterId[Random.Range(0,monsterId.Count)];
        //当前波怪物数量
        nowNum = monsterNumOneWave;
        //创建怪物
        CreateMonster();
        // 减少波数
        --maxWave;
        GameLevelMgr.Instance.ChangeNowWaveNum(1);
    }

    private void CreateMonster()
    {
        //获取当前怪物数据
        MonsterData monsterData=GameDataMgr.Instance.monsterData[nowId-1];
        //创建怪物预设体
        GameObject Obj = Instantiate(Resources.Load<GameObject>(monsterData.res), this.transform.position, Quaternion.identity);
        //为创建的怪物添加脚本并初始化
        MonsterObj monsterObj= Obj.AddComponent<MonsterObj>();
        monsterObj.InitInfo(monsterData);
        --nowNum;
        if (nowNum>0)
        {
            Invoke("CreateMonster", createOffsetTime);
        }
        else
        {
            if(!IsWaveOver())
                Invoke("CreateWave", delayTime);
        }

    }

    public bool IsWaveOver()
    {
        return nowNum==0?true:false;
    }
}
