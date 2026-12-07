using UnityEngine;
// This script manages audio playback for the game, including background music and sound effects.
// It uses the Singleton pattern to ensure only one instance of the AudioManager exists in the scene.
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
    // Public methods to play specific sound effects
    // These methods can be called from other scripts to trigger sound effects 
    // for jumping, collecting coins, killing enemies, and game over events.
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
