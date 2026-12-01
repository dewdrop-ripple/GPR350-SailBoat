using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonOptions : MonoBehaviour
{
    public void LoadScene(string sceneName) { SceneManager.LoadScene(sceneName); }

    public void Quit() { Application.Quit(); }
}
