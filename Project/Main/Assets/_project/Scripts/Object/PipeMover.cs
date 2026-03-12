using UnityEngine;

public class PipeMover : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.IsGameOver())
            return;

        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
            return;
        }

        transform.position += Vector3.left * speed * Time.deltaTime;
    }
}