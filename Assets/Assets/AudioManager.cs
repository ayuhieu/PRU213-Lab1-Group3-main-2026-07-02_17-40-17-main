using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip winMusic;
    public AudioClip loseMusic;

    [Header("Sound Effects")]
    public AudioClip rewardSound;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayMenuMusic();
    }

    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic, true);
    }

    public void PlayGameMusic()
    {
        PlayMusic(gameMusic, true);
    }

    public void PlayWinMusic()
    {
        PlayMusic(winMusic, false);
    }

    public void PlayLoseMusic()
    {
        PlayMusic(loseMusic, false);
    }

    public void PlayRewardSound()
    {
        if (rewardSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(rewardSound);
        }
    }

    private void PlayMusic(AudioClip clip, bool loop)
    {
        if (clip == null || musicSource == null) return;

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }
}