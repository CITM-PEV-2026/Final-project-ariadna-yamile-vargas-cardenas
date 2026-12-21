using UnityEngine;
using UnityEngine.SceneManagement;

public class backToMain : MonoBehaviour
{
    public void LoadScene()
    {
        SceneManager.LoadScene("main");
    }
}
