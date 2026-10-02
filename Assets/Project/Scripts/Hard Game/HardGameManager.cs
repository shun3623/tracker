using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class HardGameManager : MonoBehaviour
{
    public static HardGameManager Instance;

    // ルール表示用変数
    public GameObject InfoPanel;
    private bool gameStarted = false;

    // アイテム用変数
    public GameObject itemPrefab;       // 配置するアイテムのPrefab
    public int totalItems = 5;          // 配置するアイテムの数
    private int collectedItems = 0;
    public Image itemIcon;
    public Text itemCountText;

    // バフアイテム用変数
    public GameObject BufItemPrefab;
    public int totalBufItems = 10;

    // ゲームタイム用変数
    public float gameTime = 50f;
    public Text timerText;

    // フェードアウト演出用変数
    public Image fadePanel;             // フェード用のUIパネル
    public float fadeDuration = 1.0f;   // フェードの完了にかかる時間
    public Image ClearfadePanel;


    // SE用変数
    private AudioSource audioSource = null;
    public AudioClip damageSE;

    public Transform Player;
    public Transform enemy;

    bool isGameOver = false;
    bool isGameClear = false;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateItemUI();

        
        InfoPanel.SetActive(true);
        Time.timeScale = 0f;
        
         audioSource = GetComponent<AudioSource>();
        

    }

    void Update()
    {
        if(!gameStarted)
        {
            if(Input.GetKeyDown(KeyCode.Return))
            {
                StartGame();
            }
            return;
        }

        if (isGameOver) return;
        if (isGameClear) return;

        gameTime -= Time.deltaTime;
        timerText.text = "Time: " + Mathf.Ceil(gameTime).ToString();

        if (gameTime <= 0 && collectedItems == totalItems)
        {
            StartCoroutine(GameClear());
        }

        float dist = Vector2.Distance(Player.position, enemy.position);
        if (dist < 1f || (gameTime <= 0 && collectedItems < totalItems))
        {
            StartCoroutine(FadeOutAndLoadScene());
        }

    }
    
    void StartGame()
    {
        gameStarted = true;
        InfoPanel.SetActive(false);
        Time.timeScale = 1f;    // ゲームを再開
    }
    

    public void ItemCollected()
    {
        
        collectedItems++;

        UpdateItemUI();
    }

    void UpdateItemUI()
    {
        itemCountText.text = $"{collectedItems} / {totalItems}";
    }

    public bool IsGgameOverOrClear()
    {
        return isGameOver || isGameClear;
    }

    
    public void PlaySE(AudioClip clip)
    {
        if(audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.Log("オーディオソースが設定されていません");
        }
    }
    

    public IEnumerator FadeOutAndLoadScene()
    {
        isGameOver = true;
        HardGameManager.Instance.PlaySE(damageSE);

        SpriteRenderer playerRenderer = Player.GetComponent<SpriteRenderer>();
        Color playerStartColor = playerRenderer.color;
        Color playerEndColor = Color.red;

        var playerControllerHard = Player.GetComponent<PlayerControllerHard>();
        if (playerControllerHard != null)
        {
            playerControllerHard.canMove = false;
            playerControllerHard.ForceIdle();

        }
        var EnemyControllerHard = enemy.GetComponent<EnemyControllerHard>();
        if (EnemyControllerHard != null)
        {
            EnemyControllerHard.canMove = false;
            EnemyControllerHard.ForceIdle();
        }

        fadePanel.enabled = true;           // パネルを有効化
        float elapsedTime = 0.0f;           // 経過時間を初期化
        Color startColor = fadePanel.color; // フェードパネルの開始色を取得
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 1.0f); // フェードパネルの最終色を設定

        // フェードアウトアニメーションを実行
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;                          // 経過時間を増やす
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);    // フェードの進行度を計算
            fadePanel.color = Color.Lerp(startColor, endColor, t);  // パネルの色を変更してフェードアウト

            // プレイヤーのカラーを赤に
            if (playerRenderer != null)
            {

                playerRenderer.color = Color.Lerp(playerStartColor, playerEndColor, t);
            }

            yield return null;                                      // 1フレーム待機
        }

        fadePanel.color = endColor;
        if (playerRenderer != null) playerRenderer.color = playerEndColor;

        SceneManager.LoadScene("Game Over Scene");
    }

    public IEnumerator GameClear()
    {
        isGameClear = true;

        ClearfadePanel.enabled = true;           // パネルを有効化
        float elapsedTime = 0.0f;           // 経過時間を初期化
        Color startColor = fadePanel.color; // フェードパネルの開始色を取得
        Color endColor = new Color(1f, 1f, 1f, 1f); // フェードパネルの最終色を設定

        var PlayerControllerHard = Player.GetComponent<PlayerControllerHard>();
        if (PlayerControllerHard != null)
        {
            PlayerControllerHard.canMove = false;
            PlayerControllerHard.ForceIdle();

        }
        var EnemyControllerHard = enemy.GetComponent<EnemyControllerHard>();
        if (EnemyControllerHard != null)
        {
            EnemyControllerHard.canMove = false;
            EnemyControllerHard.ForceIdle();
        }

        // クリア時フェードアウトアニメーション
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);
            ClearfadePanel.color = Color.Lerp(startColor, endColor, t);
            yield return null;
        }

        ClearfadePanel.color = endColor;

        SceneManager.LoadScene("Game Clear Scene");
    }
}
