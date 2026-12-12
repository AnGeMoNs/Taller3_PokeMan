
using UnityEngine;
public class AudioManager : MonoBehaviour
{
    [Header("Fuentes de audio")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioSource resultSource;

    [Header("Sonidos")]
    [SerializeField] private AudioClip startMusic;
    [SerializeField] private AudioClip ghostMove;
    [SerializeField] private AudioClip eatingKetchup;
    [SerializeField] private AudioClip deadSound;
    [SerializeField] private AudioClip victorySound;

    [Header("Volumen")]
    [Range(0f, 1f)]
    [SerializeField] private float startVolume = 0.7f;

    [Range(0f, 1f)]
    [SerializeField] private float ghostVolume = 0.3f;

    [Range(0f, 1f)]
    [SerializeField] private float effectsVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float resultVolume = 0.9f;

    private bool roundActive;
    private bool introPending;
    private bool introPlaying;
    private bool audioPaused;

    private void Awake()
    {
        if (musicSource == null ||
            effectsSource == null ||
            resultSource == null)
        {
            Debug.LogError(
                "AudioManager: Faltan fuentes de audio."
            );

            enabled = false;
        }
    }

    private void Update()
    {
        if (!roundActive)
        {
            return;
        }

        // Pausar los sonidos de la partida
        if (Time.timeScale == 0f)
        {
            PauseAudio();
            return;
        }

        // Reanudar los sonidos
        if (audioPaused)
        {
            ResumeAudio();
        }

        // Reproducir musica inicial
        if (introPending)
        {
            introPending = false;

            if (startMusic != null)
            {
                musicSource.clip = startMusic;
                musicSource.loop = false;
                musicSource.volume = startVolume;

                musicSource.Play();

                introPlaying = true;
            }
            else
            {
                PlayGhostMove();
            }
        }

        // Cuando termina la musica inicial,
        // comienza el sonido de los Gengar
        if (introPlaying && !musicSource.isPlaying)
        {
            introPlaying = false;

            PlayGhostMove();
        }
    }

    public void BeginRound()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        StopAllSounds();

        roundActive = true;
        introPending = true;
    }

    private void PlayGhostMove()
    {
        if (ghostMove == null)
        {
            return;
        }

        musicSource.clip = ghostMove;
        musicSource.loop = true;
        musicSource.volume = ghostVolume;

        musicSource.Play();
    }

    public void PlayCollect()
    {
        PlayEffect(eatingKetchup);
    }

    public void PlayDamage()
    {
        PlayEffect(deadSound);
    }

    private void PlayEffect(AudioClip clip)
    {
        if (!isActiveAndEnabled ||
            !roundActive ||
            Time.timeScale == 0f ||
            clip == null)
        {
            return;
        }

        effectsSource.clip = clip;
        effectsSource.loop = false;
        effectsSource.volume = effectsVolume;

        effectsSource.Play();
    }

    public void PlayVictory()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        StopGameplaySounds();

        PlayResult(victorySound);
    }

    public void PlayDefeat()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        StopGameplaySounds();

        PlayResult(deadSound);
    }

    private void PlayResult(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        resultSource.clip = clip;
        resultSource.loop = false;
        resultSource.volume = resultVolume;

        resultSource.Play();
    }

    private void PauseAudio()
    {
        if (audioPaused)
        {
            return;
        }

        musicSource.Pause();
        effectsSource.Pause();

        audioPaused = true;
    }

    private void ResumeAudio()
    {
        if (!audioPaused)
        {
            return;
        }

        musicSource.UnPause();
        effectsSource.UnPause();

        audioPaused = false;
    }

    private void StopGameplaySounds()
    {
        musicSource.Stop();
        effectsSource.Stop();

        roundActive = false;
        introPending = false;
        introPlaying = false;
        audioPaused = false;
    }

    public void StopAllSounds()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        StopGameplaySounds();

        resultSource.Stop();
    }
}
