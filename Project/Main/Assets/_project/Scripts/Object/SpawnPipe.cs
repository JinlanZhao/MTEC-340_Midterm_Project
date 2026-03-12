using System.Collections;
using UnityEngine;

public class SpawnPipe : MonoBehaviour
{
    [Header("Pipe Prefab")]
    public GameObject pipePrefab;

    [Header("Spawn Position")]
    public float spawnX = 10f;
    public float minY = -1f;
    public float maxY = 3f;

    [Header("Difficulty")]
    public float baseSpawnInterval = 2f;
    public float minSpawnInterval = 1.2f;

    [Tooltip("Spawn interval decreases every 20 points")]
    public int scoreStep = 20;

    [Tooltip("How much the spawn interval decreases each step")]
    public float intervalDecreasePerStep = 0.2f;

    private bool skipNextPipe = false;

    private void Start()
    {
        StartCoroutine(SpawnPipeRoutine());
    }

    private IEnumerator SpawnPipeRoutine()
    {
        while (true)
        {
            if (GameManager.instance != null && GameManager.instance.IsGameOver())
            {
                yield break;
            }

            float currentInterval = GetCurrentSpawnInterval();
            yield return new WaitForSeconds(currentInterval);

            if (GameManager.instance != null && GameManager.instance.IsGameOver())
            {
                yield break;
            }

            if (skipNextPipe)
            {
                skipNextPipe = false;
                continue;
            }

            SpawnOnePipe();
        }
    }

    private void SpawnOnePipe()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPosition = new Vector3(spawnX, randomY, 0f);

        Instantiate(pipePrefab, spawnPosition, Quaternion.identity);
    }

    private float GetCurrentSpawnInterval()
    {
        int currentScore = 0;

        if (ScoreManager.instance != null)
        {
            currentScore = ScoreManager.instance.GetScore();
        }

        int difficultyLevel = currentScore / scoreStep;
        float interval = baseSpawnInterval - (difficultyLevel * intervalDecreasePerStep);

        return Mathf.Max(interval, minSpawnInterval);
    }

    public void SkipNextPipe()
    {
        skipNextPipe = true;
    }
}