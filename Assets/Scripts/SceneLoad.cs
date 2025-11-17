using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneLoad : MonoBehaviour
{
    public Animator transition;
    public AudioSource victory;
    public AudioSource defeat;

    public float transitionTime = 1f;
    public void loadMainMenu() //start scene
    {
        StartCoroutine(LoadNextLevel(0));
    }

    public void loadLevel() //level
    {
        StartCoroutine(LoadNextLevel(1));
    }

    public void loadEnd() //endscreen
    {
        defeat.Play();
        StartCoroutine(LoadNextLevel(2));
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void LoadWin()
    {
        victory.Play();
        StartCoroutine(LoadNextLevel(3));
    }

    public void LoadTutorial()
    {
        StartCoroutine(LoadNextLevel(4));
    }

    IEnumerator LoadNextLevel(int LevelIndex)
    {
        transition.SetTrigger("Start");

        yield return new WaitForSeconds(transitionTime);

        SceneManager.LoadScene(LevelIndex);
    }
}
