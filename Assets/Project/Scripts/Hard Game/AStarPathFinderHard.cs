using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinderHard
{
    public class Node
    {
        public Vector2Int pos;
        public int gCost;       // スタートからのコスト
        public int hCost;       // ゴールまでの推定コスト
        public int fCost => gCost + hCost;
        public Node parent;

        public Node(Vector2Int pos)
        {
            this.pos = pos;
        }
    }

    private int[,] grid;
    private Vector2Int gridSize;

    public AStarPathfinderHard(int[,] grid, Vector2Int gridSize)
    {
        this.grid = grid;
        this.gridSize = gridSize;
    }

    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
    {
        /*if(start.x < 0 || start.y < 0 || start.x >= gridSize.x || start.y >= gridSize.y)
        {
            Debug.LogWarning($"A* : start out of bounds {start}");
            return null;

        }
        if (goal.x < 0 || goal.y < 0 || goal.x >= gridSize.x || goal.y >= gridSize.y)
        {
            Debug.LogWarning($"A* : goal out of bounds {goal}");
            return null;

        }
        if (grid[goal.x, goal.y] == 1)
        {
            Debug.LogWarning($"A*: goal is blocked {goal}");
            return null;
        }*/
        List<Node> openList = new List<Node>();
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();

        Node startNode = new Node(start);
        openList.Add(startNode);

        while (openList.Count > 0)
        {
            // fCostが一番低いノードを探す
            Node currentNode = openList[0];
            foreach (Node node in openList)
            {
                if (node.fCost < currentNode.fCost ||
                   (node.fCost == currentNode.fCost && node.hCost < currentNode.hCost))
                {
                    currentNode = node;
                }
            }

            openList.Remove(currentNode);
            closedSet.Add(currentNode.pos);

            if (currentNode.pos == goal)
            {
                return RetracePath(currentNode);        // ゴール到達 → 経路を返す
            }

            foreach (Vector2Int neighborPos in GetNeighbors(currentNode.pos))
            {
                if (grid[neighborPos.x, neighborPos.y] == 1 || closedSet.Contains(neighborPos))
                    continue;

                int newCost = currentNode.gCost + 1;

                Node neighborNode = new Node(neighborPos);
                neighborNode.gCost = newCost;
                neighborNode.hCost = Heuristic(neighborPos, goal);
                neighborNode.parent = currentNode;

                bool isInOpen = openList.Exists(n => n.pos == neighborPos && n.gCost <= newCost);
                if (!isInOpen)
                {
                    openList.Add(neighborNode);
                }
            }
        }
        return null;
    }

    private List<Vector2Int> RetracePath(Node endNode)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Node current = endNode;

        while (current != null)
        {
            path.Add(current.pos);
            current = current.parent;
        }

        path.Reverse();
        return path;
    }

    private int Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);     // マンハッタン距離
    }

    private List<Vector2Int> GetNeighbors(Vector2Int pos)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();

        Vector2Int[] directions =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };

        foreach (var dir in directions)
        {
            Vector2Int newPos = pos + dir;
            if (newPos.x >= 0 && newPos.x < gridSize.x &&
               newPos.y >= 0 && newPos.y < gridSize.y)
            {
                neighbors.Add(newPos);
            }
        }
        return neighbors;
    }
}
