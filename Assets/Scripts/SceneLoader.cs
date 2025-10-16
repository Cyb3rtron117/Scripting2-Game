using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadMainMenu() //If the method gets called from a button, it loads the right scene
    {
        SceneManager.LoadScene("Start");
    }
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1");
    }
    public void LoadEnd()
    {
        SceneManager.LoadScene("End");
    }
    public void Exit()
    {
        Application.Quit();
    }
}
