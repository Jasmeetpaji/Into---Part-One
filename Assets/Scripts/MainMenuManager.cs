using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuManager : MonoBehaviour
{
    [Header("Chapter Scene Names")]
    public string chapter1Scene = "Chapter1";
    public string chapter2Scene = "Chapter2";
    public void OpenChapter1()
    {
        SceneManager.LoadScene(chapter1Scene);
    }
    public void OpenChapter2()
    {
        SceneManager.LoadScene(chapter2Scene);
    }
    public void ExitGame()
    {
        Debug.Log("Exiting Game...");
        Application.Quit();
    }
}