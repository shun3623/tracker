using UnityEngine;

public class Item_Hard : MonoBehaviour
{
    public AudioClip ItemSE;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            HardGameManager.Instance.ItemCollected();
            HardGameManager.Instance.PlaySE(ItemSE);
            Destroy(gameObject);
        }
    }
}
