using TMPro;
using UnityEngine;

public class TitleBlink : MonoBehaviour
{
    public float blinkSpeed = 2f;
    public float minAlpha = 0.3f;
    public float maxAlpha = 1f;

    private TextMeshProUGUI titleText;

    private void Awake()
    {
        titleText = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (titleText == null) return;

        Color color = titleText.color;
        color.a = Mathf.Lerp(minAlpha, maxAlpha, (Mathf.Sin(Time.time * blinkSpeed) + 1f) / 2f);
        titleText.color = color;
    }
}