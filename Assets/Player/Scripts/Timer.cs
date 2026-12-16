using UnityEngine;
using TMPro;
public class Timer : MonoBehaviour
{
    private TMP_Text Timertext;
    
    private float timeRemaining = 60; // Set the initial time in seconds
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Timertext = GetComponent<TMP_Text>();
    }

    
    void Update()
    {
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
        }
        Timertext.text = "Time: " + timeRemaining.ToString("F0");
    }

    
}
