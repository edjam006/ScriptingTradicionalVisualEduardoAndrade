using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Text scoreText;
    public Text winText;
    public int targetScore = 40;

    private int score = 0;
    private bool gameWon = false;

    private void Awake()
    {
        instance = this;
    }

    public void AddScore(int points)
    {
        score += points;
        scoreText.text = "Puntos: " + score;

        if (score >= targetScore && !gameWon)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        gameWon = true;
        winText.gameObject.SetActive(true);
        winText.text = "¡GANASTE! Presiona R para volver a jugar";
        Time.timeScale = 0f; 
    }

    void Update()
    {
        
        if (gameWon && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
