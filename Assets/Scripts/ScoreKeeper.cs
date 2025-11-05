using TMPro;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{

    [SerializeField] GameObject endGamePanel;
    [SerializeField] GameObject newHighScore;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI highScoreText;
    int score;
    int highScore;

    public int GetScore()
    {
        return score;
    }

    public void ModifytScore(int value)
    {
        score += value;
        Mathf.Clamp(score, 0, int.MaxValue);
    }

    public void playerDeath()
    {
        endGamePanel.SetActive(true);
        scoreText.text = score.ToString();
        highScore = PlayerPrefs.GetInt("highScore", 0);
        if (highScore < score)
        {
            highScore = score;
            PlayerPrefs.SetInt("highScore", highScore);
            newHighScore.SetActive(true);
        }
        highScoreText.text = highScore.ToString();
        Time.timeScale = 0f;
    }

}
