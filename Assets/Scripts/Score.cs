
using TMPro;
using UnityEngine;


public class Score : MonoBehaviour
{
    
    public TextMeshProUGUI scoreText;
   
    private float score;
    public TextMeshProUGUI highscore;

    private bool gameOver = false;
    // Update is called once per frame
    void Start()
    {
       FindObjectOfType<GameOver>().OnGameOver.AddListener(OnGameOver);
        highscore.text = PlayerPrefs.GetInt("HighScore",0).ToString();
    }
    void Update()
    {
       
        
        if (!gameOver) 
        {
            UpdateScore();
        }
       
    }

    void UpdateScore()
    {
        score += 1 * Time.deltaTime;
        scoreText.text = ((int)score).ToString();

        if(score >= PlayerPrefs.GetInt("HighScore",0))
        {
            PlayerPrefs.SetInt("HighScore",(int)score);
            highscore.text=score.ToString("0");
        }

    }

    void OnGameOver()
    {
        // Stop updating the score when game over
        gameOver = true;
    }
}
