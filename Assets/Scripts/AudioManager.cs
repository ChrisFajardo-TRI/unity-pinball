using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] AudioSource source;
    [SerializeField] AudioClip flipperClip;
    [SerializeField] AudioClip bumperClip;
    [SerializeField] AudioClip launchClip;
    [SerializeField] AudioClip drainClip;
    [SerializeField] AudioClip gameOverClip;

    void Awake()
    {
        Instance = this;
    }

    public void PlayFlipper() { Play(flipperClip); }
    public void PlayBumper() { Play(bumperClip); }
    public void PlayLaunch() { Play(launchClip); }
    public void PlayDrain() { Play(drainClip); }
    public void PlayGameOver() { Play(gameOverClip); }

    void Play(AudioClip clip)
    {
        if (clip != null && source != null) source.PlayOneShot(clip);
    }
}
