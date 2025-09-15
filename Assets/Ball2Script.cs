using UnityEngine;

public class Ball2Script : MonoBehaviour
{
    public AudioManager audioManager;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("BlueWall"))
        {
            audioManager.PlaySFX(audioManager.score);
        }
        else if (collision.gameObject.CompareTag("RedWalll"))
        {
            audioManager.PlaySFX(audioManager.score);
        }
        else if (collision.gameObject.CompareTag("paddle 1"))
        {
            audioManager.PlaySFX(audioManager.wallTouch2);
        }
         else if (collision.gameObject.CompareTag("paddle 2"))
        {
            audioManager.PlaySFX(audioManager.wallTouch2);
             }
        else if (collision.gameObject.CompareTag("Floor"))
        {
            audioManager.PlaySFX(audioManager.wallTouch);
        }
         else if (collision.gameObject.CompareTag("Ceiling"))
        {
            audioManager.PlaySFX(audioManager.wallTouch);
    }
  }
}
