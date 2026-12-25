using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    //看向的目标物体
    public Transform target;

    //偏移量
    public Vector3 offsetPos;
    //身体偏移高度
    public float bodyHight;
    //相机移动速度
    public float moveSpeed;
    //相机旋转速度
    public float rotSpeed;
    
    //目标位置
    private Vector3 targetPos;
    //目标角度
    private Quaternion targetRot;

    // Update is called once per frame
    void Update()
    {
        //从角色点向后偏移
        targetPos=target.position+target.forward*offsetPos.z;
        //向上偏移
        targetPos+=target.up*offsetPos.y;
        //向x轴偏移
        targetPos+=target.right*offsetPos.x;
        //移动相机
        this.transform.position=Vector3.Lerp(this.transform.position,targetPos,Time.deltaTime*moveSpeed);
        //旋转的计算
        //得到最终要看向某个点时的四元数
        targetRot = Quaternion.LookRotation(target.position + Vector3.up * bodyHight - this.transform.position);
        //让摄像机不停的向目标角度靠拢
        this.transform.rotation = Quaternion.Slerp(this.transform.rotation, targetRot, rotSpeed * Time.deltaTime);
    }

    public void setTarget(Transform t)
    {
        target=t;
    }
}
