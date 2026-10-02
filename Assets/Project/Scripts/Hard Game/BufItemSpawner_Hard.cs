using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class BufItemSpawner_Hard : MonoBehaviour
{
    public GameObject BufItemPrefab;
    public int BufItemCount = 10;
    private IEnumerator Start()
    {
        yield return null;

        for(int i = 0; i < BufItemCount; i++)
        {
            // 歩けるセルをランダム取得
            Vector2Int cell = GridManagerHard.Instance.GetRandomWalkableCell();
            Vector3 worldPos = GridManagerHard.Instance.GridToWorld(cell);

            // アイテム生成
            Instantiate(BufItemPrefab, worldPos, Quaternion.identity);
        }
        
    }
}
