using UnityEngine;

public class SpawnPipe : MonoBehaviour
{
    public GameObject pipePrefab;

    public float spawnInterval = 1.0f;
    public float spawnX = 10f;
    public float minY = -2f;
    public float maxY = 3f;

    private float timer;

    void Start()
    {
        SpawnPipePair();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnPipePair();
        }
    }

    void SpawnPipePair()
    {
        float y = Random.Range(minY, maxY);
        Instantiate(pipePrefab, new Vector3(spawnX, y, 0), Quaternion.identity);
    }
}