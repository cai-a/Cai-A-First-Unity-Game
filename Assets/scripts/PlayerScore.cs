using UnityEngine;
using TMPro;

public class PlayerScore : MonoBehaviour
{
    public int score = 0;
    public int winScore = 5;
    public int highScore = 0;
    public TMP_Text highScoreText;
    public TMP_Text scoreText;
    public TMP_Text winText;
    public GameManager gameManager;
    private const string HighScoreKey = "HighScore";

    private void Start()
    {
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        highScoreText.text = "High Score: " + highScore;
    }
    public void AddPoint()
    {
        if (gameManager.currentState != GameManager.GameState.Playing)
        {
            return;
        }
        score += 1;
        StoreHighScore();

        scoreText.text = "Score: " + score;

        Debug.Log("Score: " + score);

        if (score>=winScore) 
        {
            gameManager.WinGame();
            winText.gameObject.SetActive(true);
        }
    }

    public int StoreHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
            highScoreText.text = "High Score: " + highScore;
        }
        return highScore;
    }

    public void ResetRecord()
    {
        highScore = score;
        PlayerPrefs.SetInt(HighScoreKey, highScore);
        PlayerPrefs.Save();
        highScoreText.text = "High Score: " + highScore;
    }


}