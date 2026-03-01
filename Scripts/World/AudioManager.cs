using UnityEngine;

public class AudioManager : MonoBehaviour
{

    [SerializeField] AudioSource SFXSource;

    public AudioClip damage;
    public AudioClip gameOver;
    public AudioClip jump;
    public AudioClip bubble;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
