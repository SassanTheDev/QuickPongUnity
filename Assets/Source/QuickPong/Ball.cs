using UnityEngine;

public class Ball : MonoBehaviour
{
    public float initialSpeed = 5f;
    public float maxSpeed = 20f;
    public float speedIncreaseAmount = 0.5f;
    public Rigidbody2D rb;
    private float currentSpeed;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = initialSpeed;
        LaunchBall();
    }

    void LaunchBall()
    {
        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.Range(-0.5f, 0.5f);
        Vector2 direction = new Vector2(x, y).normalized;
        rb.linearVelocity = direction * currentSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Get the name of the specific collider hit
        string colliderName = collision.collider.gameObject.name;
        Vector2 newDirection = Vector2.zero;

        // Check which section of the paddle was hit and set the new direction
        if (colliderName.Contains("TopCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, 1f).normalized;
        }
        else if (colliderName.Contains("TopMidCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, 0.5f).normalized;
        }
        else if (colliderName.Contains("MidCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, 0f).normalized;
        }
        else if (colliderName.Contains("BotMidCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, -0.5f).normalized;
        }
        else if (colliderName.Contains("BotCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, -1f).normalized;
        }
        else if (colliderName.Contains("OpponentTopCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, 1f).normalized;
        }
        else if (colliderName.Contains("OpponentTopMidCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, 0.5f).normalized;
        }
        else if (colliderName.Contains("OpponentMidCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, 0f).normalized;
        }
        else if (colliderName.Contains("OpponentBotMidCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, -0.5f).normalized;
        }
        else if (colliderName.Contains("OpponentBotCol"))
        {
            newDirection = new Vector2(rb.linearVelocity.x > 0 ? -1f : 1f, -1f).normalized;
        }
        // If a paddle collider was hit, increase speed and apply the new velocity
        if (newDirection != Vector2.zero)
        {
            currentSpeed = Mathf.Min(currentSpeed + speedIncreaseAmount, maxSpeed);
            rb.linearVelocity = newDirection * currentSpeed;
        }
    }
}