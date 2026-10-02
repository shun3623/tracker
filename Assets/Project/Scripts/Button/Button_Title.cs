using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Button_Title : MonoBehaviour
{
    void Start()
    {
        this.GetComponent<Button>().onClick.AddListener(push);

    }

    void push()
    {
        SceneManager.LoadScene("Title Scene");
    }

    void Update()
    {
        
    }
}
