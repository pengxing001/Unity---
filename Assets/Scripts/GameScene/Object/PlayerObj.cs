using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObj : MonoBehaviour
{
    private Animator anim;
    public int atk;

    public int money;

    public float rotSpeed = 50f;

    public Transform gunFirePoint;

    public void InitPlayerInfo(int atk,int money)
    {
        this.atk = atk;
        this.money = money;
        UpdateMoney();
    }
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //设置角色移动
        anim.SetFloat("HMove", Input.GetAxis("Horizontal"));
        anim.SetFloat("VMove", Input.GetAxis("Vertical"));
        //设置角色旋转
        this.transform.Rotate(Vector3.up, Input.GetAxis("Mouse X") * rotSpeed * Time.deltaTime);
        //角色打滚
        if (Input.GetKeyDown(KeyCode.R))
            anim.SetTrigger("Roll");
        //攻击
        if(Input.GetMouseButtonDown(0))
            anim.SetTrigger("Attack");
        //蹲下
        if(Input.GetKeyDown(KeyCode.LeftShift))
            anim.SetLayerWeight(1, 1);
        if (Input.GetKeyUp(KeyCode.LeftShift))
            anim.SetLayerWeight(1, 0);
    }

    public void KnifeEvent()
    {
        Collider[]colliders = Physics.OverlapSphere(this.transform.position+Vector3.forward+Vector3.up, 1f,1<<LayerMask.NameToLayer("Monster"));
        GameDataMgr.Instance.PlaySound("Music/Knife");
        foreach (var collider in colliders)
        {
            collider.GetComponent<MonsterObj>().Wound(atk);
        }
    }

    public void ShootEvent()
    {
        RaycastHit[] hits= Physics.RaycastAll(new Ray(gunFirePoint.position, gunFirePoint.forward), 1000,
            1 << LayerMask.NameToLayer("Monster"));
        GameDataMgr.Instance.PlaySound("Music/Gun");
        foreach (var hit in hits)
        {
            MonsterObj monsterObj = hit.collider.GetComponent<MonsterObj>();
            if (monsterObj != null)
            {
                //创建特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(GameDataMgr.Instance.choseRoleInfo.hitEff));
                effObj.transform.position = hit.point;
                effObj.transform.rotation = Quaternion.LookRotation(hit.normal);
                //延迟删除特效
                Destroy(effObj,1f);
                //怪物受伤
                monsterObj.Wound(this.atk);
                break;
            }
        }
    }
    public void UpdateMoney()
    {
        UIManager.Instance.GetPanel<GamePanel>().UpdateMoney(money);
    }

    public void AddMoney(int money)
    {
        this.money += money;
        UpdateMoney();
    }
}
