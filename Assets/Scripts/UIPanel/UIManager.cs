using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    //界面单例
    private static UIManager instance=new UIManager();
    public static UIManager Instance=>instance;
    //存储canvas
    private Transform canvas=null;

    //构造函数
    private UIManager()
    {
        //初始实例化canvas，保证唯一性
        GameObject canvasObj = GameObject.Instantiate(Resources.Load<GameObject>("UI/Canvas"));
        canvas = canvasObj.transform;
        GameObject.DontDestroyOnLoad(canvas);
    }
    //界面存储字典
    private Dictionary<string,BasePanel>uiPanelDic=new Dictionary<string, BasePanel>();
    //显示界面
    public T ShowPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        //如果字典纯在则返回
        if (uiPanelDic.ContainsKey(panelName))
        {
            uiPanelDic[panelName].ShowPanel();
            return uiPanelDic[panelName] as T;
        }
        //获取预制体
        GameObject panelRes = GameObject.Instantiate(Resources.Load<GameObject>("UI/"+panelName));
        panelRes.transform.SetParent(canvas.transform,false);
        //获取脚本
        T panel=panelRes.GetComponent<T>();
        //存入字典
        uiPanelDic.Add(panelName,panel);
        //调用显示方法
        panel.ShowPanel();
        return panel;
    }
    //隐藏界面
    public void HidePanel<T>(bool isShowEffect) where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (uiPanelDic.ContainsKey(panelName))
        {
            //判断是否需要淡出效果
            if (isShowEffect)
            {
                uiPanelDic[panelName].HidePanel(() =>
                {
                    //删除物体对象并移出字典防止内存溢出
                    GameObject.Destroy(uiPanelDic[panelName].gameObject);
                    uiPanelDic.Remove(panelName);
                });
            }
            else
            {
                GameObject.Destroy(uiPanelDic[panelName].gameObject);
                uiPanelDic.Remove(panelName);
            }
        }
        else
        {
            Debug.Log("不包含该界面");
        }
    }
    //获取界面
    public T GetPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        //如有则返回没有则返回空
        if (uiPanelDic.ContainsKey(panelName))
            return uiPanelDic[panelName]as T;
        return null;
    }
}
