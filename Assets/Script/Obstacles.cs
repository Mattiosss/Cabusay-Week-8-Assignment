using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float speed = 5f;
    private Transform player;
    private float destroyY = -6f;
    private float collisionRange = 0.7f;

    void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform;
    }

    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
            return;
        }

        CheckCollision();
    }

    void CheckCollision()
    {
        if (player == null) return;

        float xDiff = Mathf.Abs(transform.position.x - player.position.x);
        float yDiff = Mathf.Abs(transform.position.y - player.position.y);

        if (xDiff < collisionRange && yDiff < collisionRange)
        {
            player.GetComponent<PlayerController>().TakeDamage(5);
            Destroy(gameObject);
        }
    }
}
