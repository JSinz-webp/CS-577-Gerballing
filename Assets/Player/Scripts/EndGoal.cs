using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class EndGoal : MonoBehaviour
{
    [SerializeField] private SceneAsset sceneAsset; // Reference to the next scene to load
    private string nextScene; // Reference to the next scene to load

    void Awake()
    {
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
            SceneManager.LoadScene(nextScene);
        }
    }
}
