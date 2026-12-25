using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipPanel : BasePanel
{
    public Button sureButton;
    public Text showText;
    public override void Init()
    {
        sureButton.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<TipPanel>(true);
        });
    }

    public void ShowText(string text)
    {
        showText.text = text;
    }
}
