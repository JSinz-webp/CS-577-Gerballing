using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class Timer : MonoBehaviour
{
    private TMP_Text Timertext;
    private GameObject time_up;
    [SerializeField] 
    public float timeRemaining = 60;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Timertext = GetComponent<TMP_Text>();
        time_up = GameObject.Find("Event_Text");
        time_up.SetActive(false); // Hide the "Time Up" text at the start
    }

    IEnumerator TimeUp()
    {
        time_up.TryGetComponent(out TMP_Text timeUpText);
        timeUpText.text = "Time Up!!!";
        time_up.SetActive(true);
        Time.timeScale = 0; // Pause the game
        
        yield return new WaitForSecondsRealtime(3); // Wait for 3 seconds in real time
        Time.timeScale = 1; // Resume the game

        ScoreCounter.resetScore(); // Reset the score

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Reload the current scene
    }
    
    void Update()
    {
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            StartCoroutine(TimeUp());
        }
        Timertext.text = "Time: " + timeRemaining.ToString("F0");
    }

    
}
