using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private bool gameOver = false;

    public GameObject gameOverUI;

    void Awake()
    {
        instance = this;
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    public void GameOver()
    {
        if (gameOver) return;

        gameOver = true;

        Debug.Log("Game Over");

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}