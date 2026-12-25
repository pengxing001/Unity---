using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
    //血量
    public Image imgBlood;
    public Text texBlood;
    
    //数据
    public Text texWaveNum;
    public Text textMoney;
    
    //返回按钮
    public Button btnBack;
    
    //塔防建造
    public Transform towerUITransform;

    public int hpW;
    //造塔按钮
    public List<TowerBtn>towerBtns=new List<TowerBtn>();  
    //当前造塔地点
    private TowerPoint nowTowerPoint;
    //用来检测是否需要输入
    private bool checkInput;
    public override void Init()
    {
        btnBack.onClick.AddListener(() =>
            {
                UIManager.Instance.HidePanel<GamePanel>(true);
                SceneManager.LoadScene("BeginScene");
                //接触鼠标限制
                Cursor.lockState = CursorLockMode.None;
            });
        //锁定鼠标
        Cursor.lockState = CursorLockMode.Confined;
    }

    //更新血条
    public void UpdateBlood(int hp,int maxHp)
    {
        texBlood.text = hp.ToString()+"/"+maxHp.ToString();
        (imgBlood.transform as RectTransform).sizeDelta=new Vector2((float)hp/maxHp*hpW,35);
    }
    //更新波数
    public void UpdateWaveNum(int nowNum,int maxNum)
    {
        texWaveNum.text = nowNum.ToString()+"/"+maxNum.ToString();
    }
    //更新金币
    public void UpdateMoney(int nowMoney)
    {
        textMoney.text = nowMoney.ToString();
    }
    //更新显示界面
    public void UpdateTowerChosePanel(TowerPoint towerPoint)
    {
        nowTowerPoint = towerPoint;
        //传入的造塔点为空，隐藏显示栏,不进行交互
        if (nowTowerPoint==null)
        {
            //取消输入
            checkInput = false;
            //隐藏下方造塔按钮
            towerUITransform.gameObject.SetActive(false);
        }
        else
        {
            //检测输入
            checkInput = true;
            //显示造塔点按钮
            towerUITransform.gameObject.SetActive(true);
            //还未建塔
            if (nowTowerPoint.towerNowInfo==null)
            {
                for (int i=0;i<towerBtns.Count;i++)
                {
                    towerBtns[i].gameObject.SetActive(true);
                    towerBtns[i].InitInfo(nowTowerPoint.towerInitNum[i]-1,"数字键"+(i+1));
                }
            }
            else
            {
                foreach (var btn in towerBtns)
                {
                    btn.gameObject.SetActive(false);
                }
                towerBtns[1].gameObject.SetActive(true);
                towerBtns[1].InitInfo(nowTowerPoint.towerNowInfo.next,"空格键");
            }
        }
    }

    protected override void Update()
    {
        base.Update();
        if (!checkInput)return;
        //没建过塔就检测输入
        if (nowTowerPoint.towerNowInfo == null)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                nowTowerPoint.CreateTower(nowTowerPoint.towerInitNum[0]);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                nowTowerPoint.CreateTower(nowTowerPoint.towerInitNum[1]);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                nowTowerPoint.CreateTower(nowTowerPoint.towerInitNum[2]);
            }
        }
        //建过塔则检测升级
        else
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                nowTowerPoint.CreateTower(nowTowerPoint.towerNowInfo.next);
            }
        }
    }
}
