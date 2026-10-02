using System.Collections;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform player;            // プレイヤーのTransform
    public float moveSpeed = 2f;        // 移動スピード
    Animator animator;
    public bool canMove = true;

    // グリッド関連
    public int[,] grid;                 // マップの障害物データ
    public Vector2Int gridSize;         // マップ全体のサイズ

    private AStarPathfinder pathfinder; // A*アルゴリズム
    private List<Vector2Int> currentPath;
    private int pathIndex = 0;

    private bool isMovingCell = false;
    private Vector2Int targetGridIndex;

    [SerializeField] LayerMask SolidObjectsLayer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // GridManager が生成済みで grid が準備されていることを前提にする
        if(GridManager.Instance == null)
        {
            Debug.LogError("GridManager がシーンにありません");
            return;
        }

        pathfinder = new AStarPathfinder(GridManager.Instance.grid, GridManager.Instance.gridSize);
    }
    void Update()
    {
        if (GridManager.Instance == null) return;

        if(!isMovingCell)
        {
            if (!canMove) return;

            // 経路がない or ゴールに到達したら再計算
            if(currentPath == null || pathIndex >= currentPath.Count)
            {
                Vector2Int startIndex = GridManager.Instance.WorldToGrid(transform.position);
                Vector2Int goalIndex = GridManager.Instance.WorldToGrid(player.position);

                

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
        Vector3 targetWorld = GridManager.Instance.GridToWorld(targetGridIndex);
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
