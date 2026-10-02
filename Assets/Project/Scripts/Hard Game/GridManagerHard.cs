using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class GridManagerHard : MonoBehaviour
{
    public static GridManagerHard Instance;

    [Header("Tilemaps")]
    public Tilemap groundTilemap;       // 歩ける床タイルのTilemap
    public Tilemap obstacleTilemap;     // 木が置いてあるタイルマップ


    public Vector2Int gridSize;         // マップの大きさ
    public Vector3Int gridOrigin;       // マップの原点
    public int[,] grid;     // 0 = 通れる, 1 = 通れない

    public Tilemap tilemap;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        if (obstacleTilemap == null)
        {
            //Debug.LogError("GridManager: obstacleTilemap が割り当てられていません");
            return;
        }

        // Tilemap のセル範囲を取得して grid を初期化(自動)
        BoundsInt bounds = obstacleTilemap.cellBounds;
        gridOrigin = bounds.min;
        gridSize = new Vector2Int(bounds.size.x, bounds.size.y);

        grid = new int[gridSize.x, gridSize.y];

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                Vector3Int tilePos = new Vector3Int(gridOrigin.x + x, gridOrigin.y + y, 0);

                TileBase groundTile = groundTilemap.GetTile(tilePos);
                TileBase tile = obstacleTilemap.GetTile(tilePos);

                if (groundTile == null)
                {
                    // 床がない → マップ外
                    grid[x, y] = 1;
                }
                else if (tile != null)
                {
                    // 床はあるけど障害物がある
                    grid[x, y] = 1;
                }
                else
                {
                    // 床があって障害物がない → 通れる
                    grid[x, y] = 0;
                }
            }
        }
    }

    public bool IsWalkable(Vector2Int gridIndex)
    {
        if (gridIndex.x < 0 || gridIndex.y < 0 || gridIndex.x >= gridSize.x || gridIndex.y >= gridSize.y)
            return false;

        return grid[gridIndex.x, gridIndex.y] == 0;
    }

    // ワールド座標 -> grid配列用インデックス(0..gridSize-1)
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3Int cell = obstacleTilemap.WorldToCell(worldPos);

        return new Vector2Int(cell.x - gridOrigin.x, cell.y - gridOrigin.y);
    }

    // grid配列インデックス -> ワールド位置(セルの中心)
    public Vector3 GridToWorld(Vector2Int gridIndex)
    {
        Vector3Int cell = new Vector3Int(gridIndex.x + gridOrigin.x, gridIndex.y + gridOrigin.y, 0);
        return obstacleTilemap.GetCellCenterWorld(cell);
    }

    // アイテムランダム配置準備
    public Vector2Int GetRandomWalkableCell()
    {
        List<Vector2Int> walkableCells = new List<Vector2Int>();

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                if (grid[x, y] == 0)    // 通行可能セルだけ追加
                {
                    walkableCells.Add(new Vector2Int(x, y));
                }
            }
        }

        if (walkableCells.Count == 0)
        {
            //Debug.LogWarning("通れるセルが存在しません");
            return Vector2Int.zero;
        }
        return walkableCells[Random.Range(0, walkableCells.Count)];
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return new Vector3(cell.x + gridOrigin.x + 0.5f, cell.y + gridOrigin.y + 0.5f, 0f);
    }
}
