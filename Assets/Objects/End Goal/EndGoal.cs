using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using TMPro;

public class EndGoal : MonoBehaviour
{
    [SerializeField] private SceneAsset sceneAsset; // Reference to the next scene to load
    private string nextScene; // Reference to the next scene to load
    private GameObject Event_Text;
    private AudioSource audioSource;

    void Awake()
    {
        Event_Text = GameObject.Find("Event_Text");
        audioSource = GetComponent<AudioSource>();

        if (sceneAsset != null)
        {
            nextScene = sceneAsset.name; // Get the name of the next scene from the SceneAsset
        }
        else
        {
            Debug.LogError("SceneAsset reference is missing in EndGoal script.");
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

        audioSource.Play(); // Play the goal sound
        Time.timeScale = 0.2f; // Pause the game
        Debug.Log("Time scale set to 0.2. Game slowed.");

        yield return new WaitForSecondsRealtime(3); // Wait for 3 seconds

        Debug.Log("Loading next scene: " + nextScene);
        Time.timeScale = 1; // Resume the game
        Debug.Log("Time scale set to 1. Game resumed.");

        SceneManager.LoadScene(nextScene);
    }
}
