using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class BasePanel : MonoBehaviour
{
    private CanvasGroup canvasGroup=null;
    private bool isShow = false;
    private float speed = 10;
    private UnityAction hidePanelEvent=null;

    protected virtual void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

    }

    // Start is called before the first frame update
    protected virtual void Start()
    {
        Init();
    }

    public abstract void Init();

    public virtual void ShowPanel()
    {
        canvasGroup.alpha = 0;
        isShow = true;
    }

    public virtual void HidePanel(UnityAction hidePanelAction)
    {
        canvasGroup.alpha = 1;
        isShow = false;
        hidePanelEvent = hidePanelAction;
    }

// Update is called once per frame
    protected virtual void Update()
    {
        if (isShow && canvasGroup.alpha != 1)
        {
            canvasGroup.alpha += Time.deltaTime * speed;
            if (canvasGroup.alpha >= 1)
                canvasGroup.alpha = 1;
        }
        else if (!isShow && canvasGroup.alpha != 0)
        {
            canvasGroup.alpha -= Time.deltaTime * speed;
            if (canvasGroup.alpha <= 0)
            {
                canvasGroup.alpha = 0;
                hidePanelEvent?.Invoke();
            }
        }
    }
}
