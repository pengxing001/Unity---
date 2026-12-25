using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChoseRolePanel : BasePanel
{
    public Button btnLeft;
    public Button btnRight;
    public Button btnStart;
    public Button btnBack;
    public Button btnUnlock;
    public Text texRoleName;
    public Text playerHasMoney;
    public Text roleUnlockMoney;

    
    private int currentRoleIndex=0;
    private RoleInfo currentRoleInfo;
    private GameObject currentRoleObj;
    private Transform roleInsPlace;
    public override void Init()
    {
        //查找场景中寻找角色放置位置
        roleInsPlace = GameObject.Find("RolePlace").transform;
        //按钮绑定事件
        btnLeft.onClick.AddListener(() =>
        {
            currentRoleIndex--;
            if (currentRoleIndex < 0)
                currentRoleIndex=GameDataMgr.Instance.roleInfos.Count-1;
            //更新界面
            UpdatePanelInfo();
        });
        btnRight.onClick.AddListener(() =>
        {
            currentRoleIndex++;
            if (currentRoleIndex >= GameDataMgr.Instance.roleInfos.Count)
                currentRoleIndex=0;
            //更新界面
            UpdatePanelInfo();
        });
        btnUnlock.onClick.AddListener(() =>
        {
            //如果钱充足
            if (GameDataMgr.Instance.playerData.hasMoney>=currentRoleInfo.lockMoney)
            {
                //修改数据
                GameDataMgr.Instance.playerData.hasMoney -= currentRoleInfo.lockMoney;
                GameDataMgr.Instance.playerData.hasRole.Add(currentRoleIndex);
                //更新界面
                UpdatePanelInfo();
                UIManager.Instance.ShowPanel<TipPanel>().ShowText("购买角色成功");
                //记录数据
                GameDataMgr.Instance.SaveplayerData();
            }
            //如果资金不足
            else
            {
                UIManager.Instance.ShowPanel<TipPanel>().ShowText("金钱不足");
            }
        });
        btnStart.onClick.AddListener(() =>
        {
            GameDataMgr.Instance.choseRoleInfo=currentRoleInfo;
            UIManager.Instance.HidePanel<ChoseRolePanel>(true);
            UIManager.Instance.ShowPanel<ChoseScenePanel>();
        });
        btnBack.onClick.AddListener(() =>
        {
            Camera.main.GetComponent<CameraAnimator>().TurnRight(() =>
            {
                UIManager.Instance.HidePanel<ChoseRolePanel>(true);
                UIManager.Instance.ShowPanel<BeginPanel>();
            });
        });
        UpdatePanelInfo();
    }

    private void UpdatePanelInfo()
    {
        if (currentRoleObj != null)
        {
            Destroy(currentRoleObj);
            currentRoleObj = null;
        }
        //更新数据
        currentRoleInfo=GameDataMgr.Instance.roleInfos[currentRoleIndex];
        //更新界面
        texRoleName.text = currentRoleInfo.tips;
        playerHasMoney.text=GameDataMgr.Instance.playerData.hasMoney.ToString();
        if (currentRoleInfo.lockMoney>0&&!GameDataMgr.Instance.playerData.hasRole.Contains(currentRoleIndex))
        {
                btnStart.gameObject.SetActive(false);
                btnUnlock.gameObject.SetActive(true);
                roleUnlockMoney.text="$:"+currentRoleInfo.lockMoney.ToString();
        }
        else
        {
            btnStart.gameObject.SetActive(true);
            btnUnlock.gameObject.SetActive(false);
        }
        //实例化角色
        currentRoleObj = GameObject.Instantiate(Resources.Load<GameObject>(currentRoleInfo.res), roleInsPlace.position, roleInsPlace.rotation);
    }

    public override void HidePanel(UnityAction hidePanelAction)
    {
        if (currentRoleObj != null)
        {
            Destroy(currentRoleObj);
            currentRoleInfo=null;
        }
        base.HidePanel(hidePanelAction);
    }
}
