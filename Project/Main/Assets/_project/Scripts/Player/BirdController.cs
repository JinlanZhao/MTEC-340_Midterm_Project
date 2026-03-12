using UnityEngine;
using System.Collections;

public class BirdController : MonoBehaviour
{
    [Header("Movement")]
    public float jumpForce = 5f;

    [Header("Gravity Settings")]
    public float normalGravity = 2.5f;
    public float lowGravity = 1.2f;

    [Header("Start Hint UI")]
    public GameObject startHintText;

    [Header("Power-Up UI")]
    public GameObject DoubleScoreText;
    public float doubleScoreTextDuration = 1f;

    public GameObject LowGravityText;
    public float lowGravityTextDuration = 1f;

    [Header("Audio")]
    public AudioClip hitSound;

    private Rigidbody2D rb;
    private AudioSource audioSource;

    private bool gameStarted = false;
    private bool scoreMultiplierActive = false;

    private Coroutine scoreMultiplierCoroutine;
    private Coroutine doubleScoreTextCoroutine;

    private Coroutine lowGravityCoroutine;
    private Coroutine lowGravityTextCoroutine;

    public bool IsScoreMultiplierActive()
    {
        return scoreMultiplierActive;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        if (rb != null)
        {
            rb.gravityScale = 0f;
        }

        if (startHintText != null)
        {
            startHintText.SetActive(true);
        }

        if (DoubleScoreText != null)
        {
            DoubleScoreText.SetActive(false);
        }

        if (LowGravityText != null)
        {
            LowGravityText.SetActive(false);
        }
    }

    private void Update()
    {
        if (GameManager.instance != null && GameManager.instance.IsGameOver())
            return;

        if (JumpInputPressed())
        {
            if (!gameStarted)
            {
                gameStarted = true;

                if (rb != null)
                {
                    rb.gravityScale = normalGravity;
                }

                if (startHintText != null)
                {
                    startHintText.SetActive(false);
                }
            }

            Jump();
        }
    }

    private bool JumpInputPressed()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            return true;

        if (Input.GetMouseButtonDown(0))
            return true;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            return true;

        return false;
    }

    private void Jump()
    {
        if (rb == null) return;

        rb.linearVelocity = Vector2.up * jumpForce;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.instance != null && GameManager.instance.IsGameOver())
            return;

        PlayHitSound();

        if (GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }
    }

    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        switch (type)
        {
            case PowerUpType.ScoreMultiplier:
                ActivateScoreMultiplier(duration);
                break;

            case PowerUpType.LowGravity:
                ActivateLowGravity(duration);
                break;
        }
    }

    private void ActivateScoreMultiplier(float duration)
    {
        if (scoreMultiplierCoroutine != null)
        {
            StopCoroutine(scoreMultiplierCoroutine);
        }

        scoreMultiplierCoroutine = StartCoroutine(ScoreMultiplierRoutine(duration));

        if (doubleScoreTextCoroutine != null)
        {
            StopCoroutine(doubleScoreTextCoroutine);
        }

        doubleScoreTextCoroutine = StartCoroutine(ShowDoubleScoreTextRoutine());
    }

    private IEnumerator ScoreMultiplierRoutine(float duration)
    {
        scoreMultiplierActive = true;
        Debug.Log("Score Multiplier ON");

        yield return new WaitForSeconds(duration);

        scoreMultiplierActive = false;
        scoreMultiplierCoroutine = null;
        Debug.Log("Score Multiplier OFF");
    }

    private IEnumerator ShowDoubleScoreTextRoutine()
    {
        if (DoubleScoreText != null)
        {
            DoubleScoreText.SetActive(true);
        }

        yield return new WaitForSeconds(doubleScoreTextDuration);

        if (DoubleScoreText != null)
        {
            DoubleScoreText.SetActive(false);
        }

        doubleScoreTextCoroutine = null;
    }

    private void ActivateLowGravity(float duration)
    {
        if (lowGravityCoroutine != null)
        {
            StopCoroutine(lowGravityCoroutine);
        }

        lowGravityCoroutine = StartCoroutine(LowGravityRoutine(duration));

        if (lowGravityTextCoroutine != null)
        {
            StopCoroutine(lowGravityTextCoroutine);
        }

        lowGravityTextCoroutine = StartCoroutine(ShowLowGravityTextRoutine());
    }

    private IEnumerator LowGravityRoutine(float duration)
    {
        if (rb != null)
        {
            rb.gravityScale = lowGravity;
        }

        Debug.Log("Low Gravity ON");

        yield return new WaitForSeconds(duration);

        if (rb != null)
        {
            rb.gravityScale = normalGravity;
        }

        lowGravityCoroutine = null;
        Debug.Log("Low Gravity OFF");
    }

    private IEnumerator ShowLowGravityTextRoutine()
    {
        if (LowGravityText != null)
        {
            LowGravityText.SetActive(true);
        }

        yield return new WaitForSeconds(lowGravityTextDuration);

        if (LowGravityText != null)
        {
            LowGravityText.SetActive(false);
        }

        lowGravityTextCoroutine = null;
    }

    private void PlayHitSound()
    {
        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
    }
}