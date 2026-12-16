using UnityEngine;
using TMPro;

public class ScoreCounter : MonoBehaviour
{
    public static int score { get; private set; } //Used by other scripts to update score
    private TMP_Text scoretext;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //Gets text components for the score display
    void Awake()
    {
        scoretext = GetComponent<TMP_Text>();
        scoretext.text = "Score: " + score;
    }

    public static void resetScore()
    {
        score = 0;
    }

    public void AddScore(int amount)
    {
        score += amount;
        if (score < 0){score = 0;} // Ensure score doesn't go below zero
        scoretext.text = "Score: " + score;
    }

}

