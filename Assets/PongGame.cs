using UnityEngine;
using TMPro;

public class PongGame : MonoBehaviour
{
    public int leftScore = 0;
    public int rightScore = 0;

    public float ballSpeed = 20f;
    public TMP_Text leftScoreText;
    public TMP_Text rightScoreText;
    public AudioManager audioManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            if (gameObject.name == "LeftGoal")
            {
                rightScore++;
                rightScoreText.text = rightScore.ToString();
                audioManager.PlaySFX(audioManager.score);
            }
            else if (gameObject.name == "RightGoal")
            {
                leftScore++;
                leftScoreText.text = leftScore.ToString();
                audioManager.PlaySFX(audioManager.score);
            }

            other.transform.position = Vector3.zero;
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;

            float xDirection = Random.value < 0.5f ? -1f : 1f;
            float yDirection = Random.Range(-0.5f, 0.5f);
            Vector2 newDir = new Vector2(xDirection, yDirection).normalized;
            rb.linearVelocity = newDir * ballSpeed;
        }
    }
}
