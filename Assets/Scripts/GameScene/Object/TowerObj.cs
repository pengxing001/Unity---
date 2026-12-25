using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerObj : MonoBehaviour
{
    //炮台头部 用于旋转 指向目标
    public Transform head;
    //开火点 用于释放攻击特效的位置
    public Transform gunPoint;
    //炮台头部旋转速度 可以写死 也可以配在表中
    private float roundSpeed = 20;
    
    //炮台关联的数据
    private TowerData info;

    //当前要攻击的目标
    private MonsterObj targetObj;
    //当前要攻击的目标们
    private List<MonsterObj> targetObjs;

    //用于计时的 用来判断攻击间隔时间
    private float nowTime;

    //用于记录怪物位置
    private Vector3 monsterPos;
    
    //数据初始化
    public void TowerInfoInit(TowerData info)
    {
        this.info=info;
    }

    // Update is called once per frame
    void Update()
    {
        //单体攻击
        if (info.type==1)
        {
            if (targetObj==null||targetObj.isDead||Vector3.Distance(targetObj.transform.position,this.transform.position)>=info.atkRange)
            {
                //为目标怪物赋值
                targetObj=GameLevelMgr.Instance.FindMonsterObj(this.transform.position,info.atkRange);
            }
            if (targetObj==null)return;
            //得到怪物位置，并且设置炮塔不低头
            monsterPos=targetObj.transform.position;
            monsterPos.y=this.transform.position.y;
            //让炮台的头部旋转起来
            head.rotation=Quaternion.Slerp(head.rotation,Quaternion.LookRotation(monsterPos - head.position),roundSpeed*Time.deltaTime);
            //判断当两个对象之间的夹角 小于一定范围时  才能让目标受伤 并且攻击间隔条件要满足
            if (Vector3.Angle(head.forward,monsterPos - head.position)<5&&Time.time-nowTime>=info.offsetTime)
            {
                //怪物受伤
                targetObj.Wound(info.atk);
                //播放音效
                GameDataMgr.Instance.PlaySound("Music/Tower");
                //创建特效
                GameObject eff=Instantiate(Resources.Load<GameObject>(info.eff),gunPoint.position,gunPoint.rotation);
                //延迟移除特效
                Destroy(eff,0.2f);
                //更新时间
                nowTime=Time.time; 
            }
        }
        //群体攻击
        else
        {
            targetObjs=GameLevelMgr.Instance.GetMonsterObjAll(this.transform.position,info.atkRange);
            if (targetObjs.Count>0&&Time.time-nowTime>info.offsetTime)
            {
                //创建特效
                GameObject eff=Instantiate(Resources.Load<GameObject>(info.eff),gunPoint.position,Quaternion.identity);
                //延迟移除特效
                Destroy(eff,0.2f);
                //怪物受伤
                foreach (var obj in targetObjs)
                {
                    obj.Wound(info.atk);
                }
                //更新时间
                nowTime=Time.time;
                
            }
        }
    }
}
