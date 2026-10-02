using UnityEngine;

public class Buf_Item : MonoBehaviour
{
    [SerializeField]private float speedMultiplier = 1f;  // 足が速くなる倍率
    public float duration = 5f;         // 効果が続く時間

    public AudioClip BufItemSE;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if(player != null)
        {
            // すでに効果中なら無効
            if(!player.isSpeedBoosted)
            {
                player.StartCoroutine(ApplySpeedBoost(player));
            }
            GameManager.Instance.PlaySE(BufItemSE);
            Destroy(gameObject);
        }
    }

    private System.Collections.IEnumerator ApplySpeedBoost(PlayerController player)
    {
        player.isSpeedBoosted = true;

        player.moveSpeed *= speedMultiplier;            // アイテムのバフ分掛ける
        yield return new WaitForSeconds(duration);      // 効果時間待つ

        player.moveSpeed /= speedMultiplier;            // 元の足の速さに戻す
        player.isSpeedBoosted = false;
    }
}
