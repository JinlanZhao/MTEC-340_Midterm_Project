using UnityEngine;

public class GiftBoxMover : MonoBehaviour
{
    public float speed = 2f;
    public float destroyX = -15f;

    public float floatSpeed = 3f;
    public float floatAmount = 0.2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.IsGameOver())
            return;
        startPosition += Vector3.left * speed * Time.deltaTime;
        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmount;
        transform.position = new Vector3(startPosition.x, startPosition.y + yOffset, startPosition.z);

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}