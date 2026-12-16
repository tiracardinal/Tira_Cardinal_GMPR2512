using UnityEngine;

public class Projectile : MonoBehaviour
{
    float speed = 10.0f;
    Vector2 velocity;
    Vector2 position;
    float lifetime = 5.0f;
    float timer = 0.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        position = transform.position;
        velocity = transform.right * speed;
    }
    public void SetDirection(Vector2 direction)
    {
        velocity = direction.normalized * speed;
    }
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        float rotateSpeed = 720f;
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);

        position += velocity * Time.deltaTime;
        transform.position = position;

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyEasy") || collision.gameObject.CompareTag("EnemyHard") || collision.gameObject.CompareTag("Boundry"))
        {
            gameObject.SetActive(false);
        }
    }
}
