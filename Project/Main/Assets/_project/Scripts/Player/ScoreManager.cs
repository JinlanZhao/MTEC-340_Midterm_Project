using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    private int score = 0;

    public TextMeshProUGUI scoreText;

    private BirdController bird;
    private GiftBoxSpawner giftBoxSpawner;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        bird = FindFirstObjectByType<BirdController>();
        giftBoxSpawner = FindFirstObjectByType<GiftBoxSpawner>();

        UpdateScoreUI();
    }

    public void AddScore()
    {
        if (GameManager.instance != null && GameManager.instance.IsGameOver())
            return;

        int oldScore = score;
        int pointsToAdd = 1;

        if (bird != null && bird.IsScoreMultiplierActive())
        {
            pointsToAdd = 2;
        }

        score += pointsToAdd;
        UpdateScoreUI();

        CheckMilestoneGift(oldScore, score);
    }

    void CheckMilestoneGift(int oldScore, int newScore)
    {
        if (giftBoxSpawner == null)
            return;

        int oldMilestone = oldScore / 10;
        int newMilestone = newScore / 10;

        if (newMilestone > oldMilestone && newScore >= 10)
        {
            giftBoxSpawner.SpawnMilestoneGift();
            Debug.Log("Gift triggered at milestone: " + (newMilestone * 10));
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    public int GetScore()
    {
        return score;
    }
}