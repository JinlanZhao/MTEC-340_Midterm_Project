using UnityEngine;

public class GiftBoxSpawner : MonoBehaviour
{
    public GameObject scoreGiftBoxPrefab;
    public GameObject lowGravityGiftBoxPrefab;

    [Range(0f, 1f)]
    public float scoreGiftChance = 0.5f;

    [Header("Spawn Position")]
    public float giftSpawnX = 5f;
    public float minY = -1.5f;
    public float maxY = 2.5f;
    public float yOffsetRange = 0.8f;

    [Header("Pipe Safety")]
    public float pipePauseDuration = 1.2f;

    private BirdController bird;
    private SpawnPipe pipeSpawner;

    void Start()
    {
        bird = FindFirstObjectByType<BirdController>();
        pipeSpawner = FindFirstObjectByType<SpawnPipe>();
    }

    public void SpawnMilestoneGift()
    {
        GameObject prefabToSpawn = null;

        if (Random.value < scoreGiftChance)
        {
            prefabToSpawn = scoreGiftBoxPrefab;
        }
        else
        {
            prefabToSpawn = lowGravityGiftBoxPrefab;
        }

        if (prefabToSpawn == null)
        {
            Debug.LogWarning("GiftBox prefab missing.");
            return;
        }

        float targetY = 0f;

        if (bird != null)
        {
            targetY = bird.transform.position.y + Random.Range(-yOffsetRange, yOffsetRange);
        }

        targetY = Mathf.Clamp(targetY, minY, maxY);

        Instantiate(prefabToSpawn, new Vector3(giftSpawnX, targetY, 0f), Quaternion.identity);

        if (pipeSpawner != null)
        {
            pipeSpawner.SkipNextPipe();;
        }

        Debug.Log("Milestone Gift Spawned");
    }
}