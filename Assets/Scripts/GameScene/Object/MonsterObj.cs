using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MonsterObj : MonoBehaviour
{
    //动画相关
    private Animator animator;
    //寻路相关，寻路组件
    private NavMeshAgent agent;
    //不变基础数据
    private MonsterData monster;
    //上一次攻击时间
    private float frontTime;
    

    private int hp;
    public bool isDead=false;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    //初始化
    public void InitInfo(MonsterData info)
    {
        //赋值
        monster = info;
        //动画控制器
        animator.runtimeAnimatorController=Resources.Load<RuntimeAnimatorController>(info.animator);
        //血量
        this.hp = info.hp;
        //速度与加速度赋值
        agent.speed=agent.acceleration = info.moveSpeed;
        //旋转速度
        agent.angularSpeed = info.roundSpeed;
        //记录到场景管理器
        // GameLevelMgr.Instance.ChangeMonsterNum(1);
        GameLevelMgr.Instance.AddMonsterObj(this);
    }
    //受伤
    public void Wound(int atk)
    {
        hp -= atk;
        //播放受伤动画
        animator.SetTrigger("Wound");
        if (hp <= 0)
        {
            //死亡
            Dead();
        }
        else
        {
            //播放音效
            GameDataMgr.Instance.PlaySound("Music/Wound");
        }
    }
    //死亡
    public void Dead()
    {
        isDead=true;
        //停止移动
        agent.isStopped=true;
        //播放动画
        animator.SetBool("Death",isDead);
        //播放音效
        GameDataMgr.Instance.PlaySound("Music/dead");
        //死亡事件,中央管理器进行加钱等操作
        
    }

    public void DeadEvent()
    {
        //动画播放完成后中央管理器进行移除物体
        Destroy(gameObject);
        //有关卡脚本之后再进行处理
        // GameLevelMgr.Instance.ChangeMonsterNum(-1);
        GameLevelMgr.Instance.RemoveMonsterObj(this);
        GameLevelMgr.Instance.isOver();
    }
    //出生之后再移动
    public void BornOver()
    {
        agent.SetDestination(MainTowerObj.Instance.transform.position);
        animator.SetBool("Run",true);
    }
    //攻击
    void Update()
    {
        if(isDead)
            return;
        if (Vector3.Distance(transform.position,MainTowerObj.Instance.transform.position) <= 5f&&
            Time.time - frontTime>=monster.atkOffst)
        {
            //记录时间
            frontTime = Time.time;
            //播放动画
            animator.SetTrigger("Atk");
        }
    }

    public void AtkEvent()
    {
        Collider[]colliders=Physics.OverlapSphere(this.transform.position+Vector3.forward+Vector3.up,1f,1<<LayerMask.NameToLayer("MainTower"));
        foreach (Collider col in colliders)
        {
            if (col.gameObject==MainTowerObj.Instance.gameObject)
            {
                MainTowerObj.Instance.GetWound(monster.atk);
            }
        }
    }
}
