using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerBtn : MonoBehaviour
{
    public Image towerImg;
    public Text towerControl;
    public Text towerMoney;

    public void InitInfo(int towerID,string checkInputStr)
    {
        towerImg.sprite = Resources.Load<Sprite>(GameDataMgr.Instance.towerDataList[towerID].imgRes);
        towerControl.text = checkInputStr;
        towerMoney.text="$"+GameDataMgr.Instance.towerDataList[towerID].money.ToString();
    }
}
