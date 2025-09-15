using UnityEngine;


public class BallScript : MonoBehaviour
{
    public AudioManager audioManager;
    private Rigidbody2D rb;
    public float speed = 50f; 

void Start()
    {
       rb = GetComponent<Rigidbody2D>();
        float xDirection = Random.value < 0.5f ? -1f : 1f;
        float yDirection = Random.Range(-0.5f, 0.5f);
        Vector2 direction = new Vector2(xDirection, yDirection).normalized;
        rb.linearVelocity = direction * speed;
    }
    void FixedUpdate()
    {
        rb.linearVelocity = rb.linearVelocity.normalized * speed;
    }
     void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            float hitFactor = (transform.position.y - collision.transform.position.y) / collision.collider.bounds.size.y;
            
            Vector2 dir = new Vector2(rb.linearVelocity.x > 0 ? 1 : -1, hitFactor).normalized;
            rb.linearVelocity = dir * speed;
        }

    }
}