using UnityEngine;
using System.Collections;

public class ItemSpawner_Hard : MonoBehaviour
{
    public GameObject itemPrefab;
    public int itemCount = 5;
    private IEnumerator Start()
    {
        yield return null;

        for (int i = 0; i < itemCount; i++)
        {
            // 歩けるセルをランダム取得
            Vector2Int cell = GridManagerHard.Instance.GetRandomWalkableCell();
            Vector3 worldPos = GridManagerHard.Instance.GridToWorld(cell);

            // アイテム生成
            Instantiate(itemPrefab, worldPos, Quaternion.identity);
        }
        
    }
}
