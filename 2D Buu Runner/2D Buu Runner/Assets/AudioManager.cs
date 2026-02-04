using UnityEngine;

/// <summary>Gestiona la música de fondo y efectos de sonido del juego.</summary>
public class AudioManager : MonoBehaviour
{
    #region Singleton

    /// <summary>Instancia única del AudioManager</summary>
    public static AudioManager Instance;

    /// <summary>Asegura que solo existe una instancia del AudioManager</summary>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #endregion

    /// <summary>AudioSource para la música de fondo</summary>
    [SerializeField] private AudioSource backgroundMusicSource;
    /// <summary>AudioSource para efectos de sonido</summary>
    [SerializeField] private AudioSource sfxSource;

    /// <summary>Clip de música de fondo</summary>
    [SerializeField] private AudioClip backgroundMusic;
    /// <summary>Clip de sonido cuando colisiona</summary>
    [SerializeField] private AudioClip collisionSFX;
    /// <summary>Clip de sonido cuando salta</summary>
    [SerializeField] private AudioClip jumpSFX;
    /// <summary>Clip de sonido Game Over</summary>
    [SerializeField] private AudioClip gameOverSFX;

    /// <summary>Volumen de la música (0-1)</summary>
    [Range(0f, 1f)] public float musicVolume = 0.7f;
    /// <summary>Volumen de efectos de sonido (0-1)</summary>
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    /// <summary>Inicializa el AudioManager y se suscribe a eventos del juego</summary>
    private void Start()
    {
        // Buscar AudioSources si no están asignados
        if (backgroundMusicSource == null)
        {
            backgroundMusicSource = gameObject.AddComponent<AudioSource>();
            backgroundMusicSource.loop = true;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
        }

        // Establecer volúmenes
        backgroundMusicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;

        // Suscribirse a eventos del GameManager
        GameManager.Instance.onPlay.AddListener(PlayBackgroundMusic);
        GameManager.Instance.onGameOver.AddListener(PlayGameOverSFX);
    }

    /// <summary>Inicia la reproducción de la música de fondo</summary>
    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && !backgroundMusicSource.isPlaying)
        {
            backgroundMusicSource.clip = backgroundMusic;
            backgroundMusicSource.Play();
            Debug.Log("Música de fondo iniciada");
        }
        else if (backgroundMusic == null)
        {
            Debug.LogWarning("Background Music no asignado en el inspector");
        }
    }

    /// <summary>Detiene la música de fondo</summary>
    public void StopBackgroundMusic()
    {
        if (backgroundMusicSource.isPlaying)
        {
            backgroundMusicSource.Stop();
            Debug.Log("Música de fondo detenida");
        }
    }

    /// <summary>Reproduce el sonido de colisión</summary>
    public void PlayCollisionSFX()
    {
        if (collisionSFX != null)
        {
            sfxSource.PlayOneShot(collisionSFX, sfxVolume);
        }
    }

    /// <summary>Reproduce el sonido de salto</summary>
    public void PlayJumpSFX()
    {
        if (jumpSFX != null)
        {
            sfxSource.PlayOneShot(jumpSFX, sfxVolume);
        }
    }

    /// <summary>Reproduce el sonido de Game Over y detiene la música</summary>
    public void PlayGameOverSFX()
    {
        StopBackgroundMusic();
        if (gameOverSFX != null)
        {
            sfxSource.PlayOneShot(gameOverSFX, sfxVolume);
        }
    }


    /// <summary>Cambia el volumen de la música</summary>
    /// <param name="volume">Volumen entre 0 y 1</param>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.volume = musicVolume;
        }
    }

    /// <summary>Cambia el volumen de los efectos de sonido</summary>
    /// <param name="volume">Volumen entre 0 y 1</param>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }
}
