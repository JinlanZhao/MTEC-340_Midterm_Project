using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    private bool scored = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bird") && !scored)
        {
            scored = true;
            ScoreManager.instance.AddScore();
        }
    }
}