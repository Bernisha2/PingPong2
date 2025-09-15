using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
   [SerializeField] public AudioSource MusicSource;
   [SerializeField] public AudioSource SFXSource;

[Header("Audio Clip")]
public AudioClip background;
public AudioClip wallTouch;
public AudioClip wallTouch2;
public AudioClip score;

private void Start()
    {
        MusicSource.clip = background;
        MusicSource.Play();

    }


public void PlaySFX(AudioClip clip)
{
    SFXSource.PlayOneShot(clip);
}
}