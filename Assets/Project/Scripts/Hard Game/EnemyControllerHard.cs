using System.Collections;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;

public class EnemyControllerHard : MonoBehaviour
{
    public Transform player;            // 追いかける対象(Player)
    public float moveSpeed;             // 移動速度
    Animator animator;
    public bool canMove = true;

    // グリッド関連
    public int[,] grid;                 // マップ全体の障害物データ
    public Vector2Int gridSize;         // マップ全体のサイズ

    // A*アルゴリズム関連
    private AStarPathfinderHard pathfinder;
    private List<Vector2Int> currentPath;
    private int pathIndex = 0;
    private bool isMovingCell = false;
    private Vector2Int targetGridIndex;

    [SerializeField] LayerMask SolidObjectLayer;

    private void Awake()
    {
        animator = GetComponent <Animator>();
    }


    void Start()
    {
        // GridManagerHard が生成済みで grid が準備されていることを前提にする
        if(GridManagerHard.Instance == null)
        {
            Debug.LogError("GridManagerHard がシーンにありません");
            return;
        }

        pathfinder = new AStarPathfinderHard(GridManagerHard.Instance.grid, GridManagerHard.Instance.gridSize);
    }

    void Update()
    {
        if (GridManagerHard.Instance == null) return;

        if(!isMovingCell)
        {
            if (!canMove) return;

            // 経路がない　or ゴールに到達したら再計算
            if(currentPath == null || pathIndex >= currentPath.Count)
            {
                Vector2Int startIndex = GridManagerHard.Instance.WorldToGrid(transform.position);
                Vector2Int goalIndex = GridManagerHard.Instance.WorldToGrid(player.position);

                currentPath = pathfinder.FindPath(startIndex, goalIndex);
                pathIndex = 0;
            }

            // 次のマスへ移動開始
            if(currentPath != null && pathIndex < currentPath.Count)
            {
                targetGridIndex = currentPath[pathIndex];
                isMovingCell = true;
                pathIndex++;
            }
        }
        else
        {
            MoveToTargetCell();
        }
    }

    public void ForceIdle()
    {
        isMovingCell = false;
        animator.SetBool("isMoving", false);
    }

    void MoveToTargetCell()
    {
        Vector3 targetWorld = GridManagerHard.Instance.GridToWorld(targetGridIndex);
        Vector2 moveDir = (targetWorld - transform.position).normalized;

        // 実際の移動
        transform.position = Vector2.MoveTowards(transform.position, targetWorld, moveSpeed * Time.deltaTime);

        // アニメーション更新
        animator.SetFloat("InputX", moveDir.x);
        animator.SetFloat("InputY", moveDir.y);
        animator.SetBool("isMoving", true);

        if((Vector2)transform.position == (Vector2)targetWorld)
        {
            isMovingCell = false;

            // 移動が終わってIdleに遷移
            animator.SetBool("isMoving", false);
        }
    }
}
