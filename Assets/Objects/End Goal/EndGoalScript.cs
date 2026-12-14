using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGoalScript : MonoBehaviour
{

    public string nextSceneLevel;
    private bool timerActive = false;
    private bool transitionActive = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private async void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (!transitionActive)
            {
                transitionActive = false;
                await Awaitable.WaitForSecondsAsync(5f);
                SceneManager.LoadScene(nextSceneLevel);
            }
            
        }
    }

    //async void EndLevel()
    //{
    //    await Awaitable.WaitForSecondsAsync(5f);
    //    SceneManager.LoadScene(nextSceneLevel);
    //}

}
