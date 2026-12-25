using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChoseScenePanel:BasePanel
{
    public Button btnStart;
    public Button btnBack;
    public Button btnLeft;
    public Button btnRight;
    public Image showImage;
    public Text showText;

    private int currentSceneIndex = 0;
    public SceneData currentSceneData;
    public override void Init()
    {
        btnStart.onClick.AddListener(() =>
        {
            //关闭界面
            UIManager.Instance.HidePanel<ChoseScenePanel>(true);
            //跳转场景
            AsyncOperation async = SceneManager.LoadSceneAsync(currentSceneData.sceneName);
            async.completed += (obj) =>
            {
                //显示界面
                UIManager.Instance.ShowPanel<GamePanel>();
                GameLevelMgr.Instance.InitInfo(currentSceneData);
            };
        });
        btnBack.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<ChoseScenePanel>(true);
            UIManager.Instance.ShowPanel<ChoseRolePanel>();
        });
        btnLeft.onClick.AddListener(() =>
        {
            currentSceneIndex--;
            if (currentSceneIndex < 0)
                currentSceneIndex = GameDataMgr.Instance.sceneDataList.Count - 1;
            //更新界面
            UpdatePanel();
        });
        btnRight.onClick.AddListener(() =>
        {
            currentSceneIndex++;
            if (currentSceneIndex >= GameDataMgr.Instance.sceneDataList.Count)
                currentSceneIndex = 0;
            //更新界面
            UpdatePanel();
        });
        //初始更新界面
        UpdatePanel();
    }
    public void UpdatePanel()
    {
        currentSceneData = GameDataMgr.Instance.sceneDataList[currentSceneIndex];
        showImage.sprite = Resources.Load<Sprite>(currentSceneData.imgRes);
        showText.text = "名称：\n"+currentSceneData.name+"\n"+"描述：\n"+currentSceneData.tips;
    }
}
