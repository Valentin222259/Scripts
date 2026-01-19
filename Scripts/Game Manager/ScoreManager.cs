using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score;

    public TMP_Text scoreText;
    public TextMeshProUGUI shopPointsText;

    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;

    public static ScoreManager instance;

    void Awake()
    { 
        instance = this;
    }

    void Start()
    {

    }

    public void ChangeScore(int points)
    {
        score += points;
        scoreText.text = "Points: " + score.ToString();
        if (shopPointsText != null)
            shopPointsText.text = "Points: " + score.ToString();
    }

    public bool SpendPoints(int points)
    {
        if (score >= points)
        {
            score -= points;
            scoreText.text = "Points: " + score.ToString();

            if (shopPointsText != null)
            { 
                shopPointsText.text = "Points: " + score.ToString(); 
            }
                

            return true;
        }
        return false;
    }

    public void HighScoreUpdate()
    {
        int highScore = PlayerPrefs.GetInt("SavedHighScore", 000);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("SavedHighScore", highScore);
            PlayerPrefs.Save();
        }
        finalScoreText.text = "Final score: " + score.ToString();
        highScoreText.text = "High score: " + highScore.ToString();
    }
}