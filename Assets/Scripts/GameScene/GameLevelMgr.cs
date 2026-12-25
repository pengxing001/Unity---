using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLevelMgr
{
    private static GameLevelMgr instance=new GameLevelMgr();
    public static GameLevelMgr Instance => instance;

    //角色
    public PlayerObj player;
    //所有出怪点
    private List<MonsterPoint>  monsterPoints = new List<MonsterPoint>();
    //记录当前还有多少波怪物
    private int nowWaveNum = 0;
    //记录总共有多少波怪物
    private int maxWaveNum = 0;
    //记录场景上的怪物数量
    // private int nowMonsterNum = 0;
    private List<MonsterObj>nowMonsterObj = new List<MonsterObj>();

    private GameLevelMgr()
    {
        
    }
    public void InitInfo(SceneData sceneData)
    {
        //显示游戏界面
        UIManager.Instance.ShowPanel<GamePanel>();
        //玩家的创建，根据之前gamedatamgr中的记录进行创建玩家
        RoleInfo roleInfo = GameDataMgr.Instance.choseRoleInfo;
        //找到玩家实例化位置
        Transform playerInsPlace=GameObject.Find("PlayerInsPlace").transform;
        //实例化角色
        GameObject palyerObjIns=GameObject.Instantiate(Resources.Load<GameObject>(roleInfo.res),playerInsPlace.position,playerInsPlace.rotation);
        //获取角色脚本
        player = palyerObjIns.GetComponent<PlayerObj>();
        //对角色数据进行初始化
        player.InitPlayerInfo(roleInfo.atk,sceneData.money);
        //让相机看向玩家
        Camera.main.gameObject.GetComponent<CameraMove>().setTarget(palyerObjIns.transform);
        //初始化中央塔血量
        MainTowerObj.Instance.UpdateHp(sceneData.towerHp, sceneData.towerHp);
    }
    //用于记录出拐点
    public void AddMonsterPoint(MonsterPoint monsterPoint)
    {
        monsterPoints.Add(monsterPoint);
    }
    //更新一共有多少波怪
    public void UpdatgeMaxNum(int num)
    {
        maxWaveNum += num;
        nowWaveNum =maxWaveNum;
        //更新界面
        UIManager.Instance.GetPanel<GamePanel>().UpdateWaveNum(nowWaveNum,maxWaveNum);
    }

    public void ChangeNowWaveNum(int num)
    {
        nowWaveNum -= num;
        //更新界面
        UIManager.Instance.GetPanel<GamePanel>().UpdateWaveNum(nowWaveNum,maxWaveNum);
    }
    //检测是否胜利
    public bool isOver()
    {
        //检测波数有没有完成
        foreach (var point in monsterPoints)
        {
            if (!point.IsWaveOver())
            {
                return false;
            }
        }
        //检测怪物数量有没有完成
        if (nowMonsterObj.Count>0)
        {
            return false;
        }
        Debug.Log("游戏胜利");
        //游戏胜利处理
        GameOverPanel overPanel= UIManager.Instance.ShowPanel<GameOverPanel>();
        overPanel.InitInfo(GameLevelMgr.Instance.player.money,true);
        return true;
    }
    // public void ChangeMonsterNum(int num)
    // {
    //     nowMonsterNum += num;
    // }
    //添加怪物
    public void AddMonsterObj(MonsterObj monsterObj)
    {
        nowMonsterObj.Add(monsterObj);
    }
    //移除怪物
    public void RemoveMonsterObj(MonsterObj monsterObj)
    {
        nowMonsterObj.Remove(monsterObj);
    }
    //找到进入攻击范围的单一怪物
    public MonsterObj FindMonsterObj(Vector3 pos,int range)
    {
        foreach (var obj in nowMonsterObj)
        {
            if (!obj.isDead && Vector3.Distance(pos, obj.transform.position) <= range) 
                return obj;
        }
        return null;
    }
    //找到进入攻击范围的所有怪物
    public List<MonsterObj> GetMonsterObjAll(Vector3 pos ,int range)
    {
        List<MonsterObj> objs = new List<MonsterObj>();
        foreach (var obj in nowMonsterObj)
        {
            if (!obj.isDead && Vector3.Distance(pos, obj.transform.position) <= range) 
                objs.Add(obj);
        }
        return objs;
    }
    /// <summary>
    /// 清空当前关卡记录的数据 避免影响下一次切关卡
    /// </summary>
    public void ClearInfo()
    {
        nowMonsterObj.Clear();
        nowWaveNum = maxWaveNum = 0;
        player = null;
    }
}
