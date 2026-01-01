using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class GameControler : MonoBehaviour
{
    public GameObject GameOver;
    public Text ScoreText;
    public int Highscore = 0;
    public static GameControler gameOver;
    void Start()
    {
        gameOver = this;
    }

    
    public void ScoreUpdate()
    {
        ScoreText.text = "Score: " + Highscore.ToString();
    }

    public void ShowGameOver()
    {
        GameOver.SetActive(true);
    }

    public void RestartGame(string levelName)
    {
        Spawner.instance.Operation = true;
        SceneManager.LoadScene(levelName);
    }
}
