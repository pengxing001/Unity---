using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverPanel : BasePanel
{
    public Text texSuccess;
    public Text texRewordTitle;
    public Text texMoney;
    public Button btnOK;
    public override void Init()
    {
        btnOK.onClick.AddListener(() =>
        {
            //隐藏面板
            UIManager.Instance.HidePanel<GamePanel>(true);
            UIManager.Instance.HidePanel<GameOverPanel>(true);
            //切换场景
            SceneManager.LoadScene("BeginScene");
            //解除鼠标限制
            Cursor.lockState = CursorLockMode.None;
        });
    }
    //初始化数据
    public void InitInfo(int money,bool win)
    {
        //修改数据
        texSuccess.text = win?"成功":"失败";
        texRewordTitle.text = "获得" + texSuccess.text + "奖励";
        texMoney.text = "$"+money.ToString();
        //存储数据
        GameDataMgr.Instance.playerData.hasMoney += money;
        GameDataMgr.Instance.SaveplayerData();
    }
}
