using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int Value = 100; // The amount of score this coin gives when collected
    private ScoreCounter scoreCounter;
    private AudioSource audioSource;

    void Start()
    {
        
        GameObject score = GameObject.Find("ScoreCounter");
        scoreCounter = score.GetComponent<ScoreCounter>();
        audioSource = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Assuming you have a ScoreCounter script attached to the player
            if (scoreCounter != null)
            {
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                {
                    r.enabled = false; // Hide the coin visually
            }
                scoreCounter.AddScore(Value); // Add the coin's value to the player's score
                audioSource.Play(); // Play the coin collection sound
            }
            
            
            Destroy(gameObject, audioSource.clip.length); // Destroy the coin after collection
        }
    }
}
