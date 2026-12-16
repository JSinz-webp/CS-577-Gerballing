using UnityEngine;
using UnityEngine.SceneManagement;

// press esc to pause, then resume or go back to the main menu
public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public string menuScene = "MainMenu";

    bool paused = false;
    CameraFollow cam;

    void Start()
    {
        pausePanel.SetActive(false);
        cam = FindFirstObjectByType<CameraFollow>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        paused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // stop the camera from spinning while moving the mouse to the buttons
        if (cam != null) cam.enabled = false;
    }

    public void Resume()
    {
        paused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        if (cam != null) cam.enabled = true;
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}
