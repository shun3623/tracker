using System.Runtime.CompilerServices;
using UnityEngine;

public class BufItem_Hard : MonoBehaviour
{
    [SerializeField] private float speedMultiplier = 1f;
    public float duration = 5f;

    public AudioClip BufItemSE;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerControllerHard player = collision.GetComponent<PlayerControllerHard>();
        if (player != null)
        {
            // すでに効果中なら無効
            if (!player.isSpeedBoosted)
            {
                player.StartCoroutine(ApplySpeedBoost(player));
            }
            HardGameManager.Instance.PlaySE(BufItemSE);
            Destroy(gameObject);
        }
    }
    private System.Collections.IEnumerator ApplySpeedBoost(PlayerControllerHard player)
    {
        player.isSpeedBoosted = true;

        player.moveSpeed *= speedMultiplier;            // アイテムのバフ分掛ける
        yield return new WaitForSeconds(duration);      // 効果時間待つ

        player.moveSpeed /= speedMultiplier;            // 元の足の速さに戻す
        player.isSpeedBoosted = false;
    }
}
