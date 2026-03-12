using UnityEngine;

public class GiftBox : MonoBehaviour
{
    public PowerUpType powerUpType = PowerUpType.ScoreMultiplier;
    public float duration = 2f;

    [Header("Audio")]
    public AudioClip powerUpSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Bird")) return;

        BirdController bird = collision.GetComponent<BirdController>();
        if (bird != null)
        {
            bird.ApplyPowerUp(powerUpType, duration);
        }

        if (powerUpSound != null)
        {
            AudioSource.PlayClipAtPoint(powerUpSound, Camera.main.transform.position);
        }

        Destroy(gameObject);
    }
}