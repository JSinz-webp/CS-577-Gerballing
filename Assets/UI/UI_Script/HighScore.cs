using UnityEngine;
using TMPro;

public class HighScore : MonoBehaviour
{
    public static int highScore { get; private set; } //Used by other scripts to update score
    private int score;
    private TMP_Text HighscoreText;
    void Awake()
    {
        HighscoreText = GetComponent<TMP_Text>();

        score = ScoreCounter.score;
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        HighscoreText.text = "High Score: " + highScore;
    }
}
