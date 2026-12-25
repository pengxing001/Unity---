using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainTowerObj : MonoBehaviour
{
    private int hp;
    private int maxHp;
    private bool isDead = false;
    
    private static MainTowerObj instance;

    public static MainTowerObj Instance=>instance;

    void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update

    //更新血量
    public void UpdateHp(int hp, int maxHp)
    {
        this.hp = hp;
        this.maxHp = maxHp;
        UIManager.Instance.GetPanel<GamePanel>().UpdateBlood(hp, maxHp);
    }
    //受伤
    public void GetWound(int dmg)
    {
        if (isDead)
            return;
        hp -= dmg;
        if (hp <= 0)
        {
            hp = 0;
            isDead = true;
            //失败处理
            GameOverPanel overPanel= UIManager.Instance.ShowPanel<GameOverPanel>();
            overPanel.InitInfo((int)(GameLevelMgr.Instance.player.money/2f),false);
        }
        UpdateHp(hp, maxHp);
    }

    private void OnDestroy()
    {
        instance = null;
    }
}
