using Unity.Collections;
using UnityEngine;

public class CameraFllow : MonoBehaviour
{
    public Transform target;                //カメラが追いかける対象の変数
    public float smoothSpeed = 0.125f;      //カメラ追従の速さ
    public Vector3 offset;                  //カメラとプレイヤーの相対的な位置の差

    void LateUpdate()
    {
        if(target != null)
        {
            //カメラの追従位置計算
            Vector3 desiredPosition = target.position + offset;
            
            //現在のカメラ位置からカメラ追従の位置へsmoothSpeedの割合で移動
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            
            //実際にカメラの位置を移動する
            transform.position = smoothedPosition;
        }
    }
}
