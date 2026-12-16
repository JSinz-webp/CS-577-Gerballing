using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int Value = 100; // The amount of score this coin gives when collected
    private ScoreCounter scoreCounter;

    void Start()
    {
        
        GameObject score = GameObject.Find("ScoreCounter");
        scoreCounter = score.GetComponent<ScoreCounter>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Assuming you have a ScoreCounter script attached to the player
            if (scoreCounter != null)
            {
                scoreCounter.AddScore(Value); // Add the coin's value to the player's score
            }

            Destroy(gameObject); // Destroy the coin after collection
        }
    }
}
