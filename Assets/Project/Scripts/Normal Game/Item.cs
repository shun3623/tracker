using UnityEngine;

public class Item : MonoBehaviour
{
    public AudioClip ItemSE;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            GameManager.Instance.ItemCollected();
            GameManager.Instance.PlaySE(ItemSE);
            Destroy(gameObject);
        }
    }
}
