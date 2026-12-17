using UnityEngine;
using TMPro;

public class PlayerScore : MonoBehaviour
{
    public int score = 0;
    public int winScore = 5;
    public int highScore = 0;
    private bool IsLastCollectible => score == winScore - 1;
    public TMP_Text highScoreText;
    public TMP_Text scoreText;
    public TMP_Text winText;
    public TMP_Text lastToCollectText;
    public GameManager gameManager;
    private const string HighScoreKey = "HighScore";
    [SerializeField] private TMP_Text newRecordText;
    [SerializeField] private float messageDuration = 2f;

    private float messageTimeRemaining;

    private void Start()
    {
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        highScoreText.text = "High Score: " + highScore;
        newRecordText.gameObject.SetActive(false);
        lastToCollectText.gameObject.SetActive(IsLastCollectible);
    }

    private void Update()
    {
        if (messageTimeRemaining > 0f)
        {
            messageTimeRemaining -= Time.deltaTime;
            if (messageTimeRemaining <= 0f)
            {
                newRecordText.gameObject.SetActive(false);
            }
        }

        if (gameManager.currentState != GameManager.GameState.Playing)
        {
            lastToCollectText.gameObject.SetActive(false);
        }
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


        lastToCollectText.gameObject.SetActive(IsLastCollectible);
        

    }

    private void StoreHighScore()
    {
        if (score > highScore)
        {
            SaveCurrentScoreAsRecord();
            newRecordText.gameObject.SetActive(true);
            messageTimeRemaining = Mathf.Max(1f, messageDuration);
        }
    }

    public void ResetRecord()
    {
        SaveCurrentScoreAsRecord();
    }

    private void SaveCurrentScoreAsRecord()
    {
        highScore = score;
        PlayerPrefs.SetInt(HighScoreKey, highScore);
        PlayerPrefs.Save();
        highScoreText.text = "High Score: " + highScore;
    }

}