using UnityEngine;


public class PaddleController : MonoBehaviour
{
    public float speed = 15f;
    public bool isLeftPaddle; // check this in Inspector for the left paddle

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float move = 0f;

        // Left paddle: W/S keys
        if (isLeftPaddle)
        {
            if (Input.GetKey(KeyCode.W))
                move = 1f;
            else if (Input.GetKey(KeyCode.S))
                move = -1f;
        }
        // Right paddle: Up/Down arrow keys
        else
        {
            if (Input.GetKey(KeyCode.UpArrow))
                move = 1f;
            else if (Input.GetKey(KeyCode.DownArrow))
                move = -1f;
        }

        rb.linearVelocity = new Vector2(0, move * speed);
    }
}