using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BeginPanel : BasePanel
{
    public Button btnStart;
    public Button btnSetting;
    public Button btnAbout;
    public Button btnQuit;
    public override void Init()
    {
        btnStart.onClick.AddListener(StartEvent);
        btnSetting.onClick.AddListener(SettingEvent);
        btnAbout.onClick.AddListener(AboutEvent);
        btnQuit.onClick.AddListener(QuitEvent);
    }
    //开始事件
    public void StartEvent()
    {
        Camera.main.gameObject.GetComponent<CameraAnimator>().TurnLeft(() =>
        {
            UIManager.Instance.HidePanel<BeginPanel>(true);
            UIManager.Instance.ShowPanel<ChoseRolePanel>();
        });
    }
    //设置事件
    public void SettingEvent()
    {
        UIManager.Instance.ShowPanel<SettingPanel>();
    }
    //关于事件
    public void AboutEvent()
    {
        Debug.Log("about event");
    }
    //退出应用
    public void QuitEvent()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
}
