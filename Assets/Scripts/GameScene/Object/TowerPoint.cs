using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerPoint : MonoBehaviour
{
    //关联塔对象
    private GameObject towerObj;
    //现在塔的信息
    public TowerData towerNowInfo;
    //塔的初始数字
    public List<int> towerInitNum;

    //创建一个塔
    public void CreateTower(int towerNum)
    {
        TowerData towerData = GameDataMgr.Instance.towerDataList[towerNum-1];
        towerNowInfo=towerData;
        //资金不足就不创建
        if(GameLevelMgr.Instance.player.money<towerData.money)
            return;
        //扣钱
        GameLevelMgr.Instance.player.AddMoney(-towerData.money);
        //先判断有没有塔，有就删除
        if (towerObj!=null)
        {
            Destroy(towerObj);
            towerObj = null;
        }
        //实例化物体
        towerObj = Instantiate(Resources.Load<GameObject>(towerNowInfo.res),this.transform.position,Quaternion.identity);
        towerObj.GetComponent<TowerObj>().TowerInfoInit(towerNowInfo);
        //建造完毕，更新界面内容
        if (towerNowInfo.next!=0)
        {
            UIManager.Instance.GetPanel<GamePanel>().UpdateTowerChosePanel(this);
        }
        else
        {
            UIManager.Instance.GetPanel<GamePanel>().UpdateTowerChosePanel(null);
        }

    }

    //角色进入建造区域
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag=="Player")
        {
            //显示建造界面
            UIManager.Instance.GetPanel<GamePanel>().UpdateTowerChosePanel(this);
        }
    }

    //角色离开建造区域
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag=="Player")
        {
            //隐藏建造界面
            UIManager.Instance.GetPanel<GamePanel>().UpdateTowerChosePanel(null);
        }
    }
}
