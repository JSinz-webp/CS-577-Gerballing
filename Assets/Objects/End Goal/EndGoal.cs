using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using TMPro;

public class EndGoal : MonoBehaviour
{
    [SerializeField] private string sceneName; // Reference to the next scene to load
    private GameObject Event_Text;
    private AudioSource audioSource;
    private ScoreCounter scoreCounter;
    private float time_score;
    void Awake()
    {
        Event_Text = GameObject.Find("Event_Text");
        audioSource = GetComponent<AudioSource>();
        scoreCounter = GameObject.Find("ScoreCounter").GetComponent<ScoreCounter>();

        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("SceneName is missing in EndGoal script.");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        

        if (other.CompareTag("Player"))
        {
            StartCoroutine(GoalScene());
        }
    }

    IEnumerator GoalScene()
    {
        Event_Text.TryGetComponent(out TMP_Text winText);
        winText.text = "Goal!!!";
        Event_Text.SetActive(true);

        time_score = GameObject.Find("Time").GetComponent<Timer>().timeRemaining;

        scoreCounter.AddScore((int)time_score); // Add the remaining time to the score

        audioSource.Play(); // Play the goal sound
        Time.timeScale = 0.2f; // Pause the game
        Debug.Log("Time scale set to 0.2. Game slowed.");

        yield return new WaitForSecondsRealtime(3); // Wait for 3 seconds

        Debug.Log("Loading next scene: " + sceneName);
        Time.timeScale = 1; // Resume the game
        Debug.Log("Time scale set to 1. Game resumed.");

        SceneManager.LoadScene(sceneName); // Load the next scene
    }
}
