using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private bool gameOver = false;

    public GameObject gameOverUI;
    public TextMeshProUGUI finalScoreText;

    [Header("Scene Names")]
    public string menuSceneName = "StartMenu";

    [Header("UI Audio")]
    public AudioClip buttonClickSound;
    public float sceneLoadDelay = 0.2f;

    private void Awake()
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

        if (finalScoreText != null && ScoreManager.instance != null)
        {
            finalScoreText.text = "Final Score: " + ScoreManager.instance.GetScore();
        }

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }
    }

    public void RestartGame()
    {
        StartCoroutine(RestartRoutine());
    }

    public void ExitGame()
    {
        StartCoroutine(ExitRoutine());
    }

    private IEnumerator RestartRoutine()
    {
        if (UIAudioManager.instance != null)
        {
            UIAudioManager.instance.PlayClick(buttonClickSound);
        }

        yield return new WaitForSeconds(sceneLoadDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator ExitRoutine()
    {
        if (UIAudioManager.instance != null)
        {
            UIAudioManager.instance.PlayClick(buttonClickSound);
        }

        yield return new WaitForSeconds(sceneLoadDelay);

        SceneManager.LoadScene(menuSceneName);
    }
}