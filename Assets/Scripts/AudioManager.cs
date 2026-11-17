using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource musicSource;

    [Header("Clips")]
    [SerializeField] AudioClip bgmClip;
    [SerializeField] AudioClip jumpClip;
    [SerializeField] AudioClip coinClip;
    [SerializeField] AudioClip enemyKillClip;
    [SerializeField] AudioClip gameOverClip;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (musicSource != null && bgmClip != null)
        {
            musicSource.clip = bgmClip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlayJump() => PlaySFX(jumpClip);
    public void PlayCoin() => PlaySFX(coinClip);
    public void PlayEnemyKill() => PlaySFX(enemyKillClip);
    public void PlayGameOver()
    {
        if (musicSource != null) musicSource.Stop();
        PlaySFX(gameOverClip);
    }

    void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
