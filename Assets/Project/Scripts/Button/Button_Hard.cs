using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Button_Hard : MonoBehaviour
{
    void Start()
    {
        this.GetComponent<Button>().onClick.AddListener(push);

    }

    void push()
    {
        SceneManager.LoadScene("Hard Game Scene");
    }
}
