using UnityEngine;
using UnityEngine.SceneManagement;


// Made by Jordan

public class ButtonOptions : MonoBehaviour
{
    public void LoadScene(string sceneName) { SceneManager.LoadScene(sceneName); }

    public void Quit() { Application.Quit(); }
}
