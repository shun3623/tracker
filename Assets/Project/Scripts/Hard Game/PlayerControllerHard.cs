using System.Collections;
using UnityEngine;

public class PlayerControllerHard : MonoBehaviour
{
    [SerializeField] LayerMask SolidObjectsLayer;
    [SerializeField] LayerMask TempleLayer;

    Animator animator;
    bool isMoving;
    public bool canMove = true;
    private Vector2 lastInput;

    public float moveSpeed = 5f;
    public bool isSpeedBoosted = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    void Update()
    {
        // ゲームオーバー or クリア時は操作無効
        if (HardGameManager.Instance == null && HardGameManager.Instance.IsGgameOverOrClear())
        {
            animator.SetBool("IsMoving", false);
            return;
        }
        if(isMoving == false)// 動いていないなら入力受付
        {
            if (!canMove) return;

            float y = Input.GetAxisRaw("Vertical");
            float x = Input.GetAxisRaw("Horizontal");
            

            // 斜め移動制限
            if(x != 0 || y != 0)
            {
                if(x != 0)y = 0;

                lastInput = new Vector2(x, y);
                animator.SetFloat("InputX", x);
                animator.SetFloat("InputY", y);

                StartCoroutine(Move(lastInput));
            }
            
        }
        animator.SetBool("IsMoving", isMoving);
    }

    public void ForceIdle()
    {
        isMoving = false;
        animator.SetBool("IsMoving", false);
    }

    IEnumerator Move(Vector3 direction)
    {
        isMoving = true;
        Vector3 targetPos = transform.position + direction;
        if(IsWalkable(targetPos) == false)
        {
            isMoving = false;
            yield break;
        }
        if(IsWalkable2(targetPos) == false)
        {
            isMoving = false;
            yield break;
        }
        // 現在とターゲットの場所が違うなら、近づけ続ける
        while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            // 近づける
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed*Time.deltaTime); // (現在地, 目標値, 速度) : 目標値に近づける
            yield return null;      //1フレーム分待つ
        }

        transform.position = targetPos;
        isMoving = false;
    }

    // 特定の位置に移動できるか判定する関数
    bool IsWalkable(Vector3 targetpos)
    {
        //targetPosを中心に円形のRayを作る:Objectぶつかったらtrueが返ってくる、ぶつかっていないならfalse
        return Physics2D.OverlapCircle(targetpos, 0.2f, SolidObjectsLayer) == false;
    }
    bool IsWalkable2(Vector3 targetpos)
    {
        return Physics2D.OverlapCircle(targetpos, 0.2f, TempleLayer) == false;
    }
}
