using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // type the exact name of the first level here in the inspector
    public string firstLevel = "Tutorial";

    void Start()
    {
        // camera script locks the mouse in levels so unlock it here
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }

    public void StartGame()
    {
        ScoreCounter.resetScore();
        SceneManager.LoadScene(firstLevel);
    }

    public void QuitGame()
    {
        // doesnt do anything in the editor, only works in the actual build
        Debug.Log("quit");
        Application.Quit();
    }
}
