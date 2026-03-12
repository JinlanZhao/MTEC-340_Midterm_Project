using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "GameScene";

    public AudioClip startSound;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void StartGame()
    {
        StartCoroutine(StartGameRoutine());
    }

    IEnumerator StartGameRoutine()
    {
        if (startSound != null)
        {
            audioSource.PlayOneShot(startSound);
        }

        yield return new WaitForSeconds(0.25f);

        SceneManager.LoadScene(gameSceneName);
    }
}