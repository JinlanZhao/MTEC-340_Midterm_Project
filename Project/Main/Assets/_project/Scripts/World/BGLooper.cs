using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BGLooper : MonoBehaviour
{
    public float speed = 0.6f;
    public Transform otherTile;
    public bool isLeader = false;

    private SpriteRenderer sr;
    private float widthWorld;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        RecalculateWidth();
    }

    private void Start()
    {
        if (isLeader && otherTile != null && widthWorld > 0f)
        {
            otherTile.position = new Vector3(
                transform.position.x + widthWorld,
                transform.position.y,
                transform.position.z
            );
        }
    }

    private void Update()
    {
        if (GameManager.instance != null && GameManager.instance.IsGameOver())
            return;

        transform.position += Vector3.left * speed * Time.deltaTime;

        if (widthWorld > 0f && otherTile != null && transform.position.x <= -widthWorld)
        {
            transform.position = new Vector3(
                otherTile.position.x + widthWorld,
                transform.position.y,
                transform.position.z
            );
        }
    }

    public void RecalculateWidth()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr.sprite == null) return;
        widthWorld = sr.bounds.size.x;
    }
}