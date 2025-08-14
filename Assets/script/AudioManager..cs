using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer & Groups")]
    [SerializeField] AudioMixer mixer;                 // drag MasterMixer
    [SerializeField] AudioMixerGroup musicGroup;       // drag Music group
    [SerializeField] AudioMixerGroup sfxGroup;         // drag SFX group

    [Header("Sources")]
    [SerializeField] AudioSource musicSource;          // 1 AudioSource for BGM (Output=Music)
    [SerializeField] AudioSource sfxSource;            // 1 AudioSource for UI/one-shots (Output=SFX)

    [Header("Clips")]
    [SerializeField] AudioClip menuMusic;              // optional if you use a real menu
    [SerializeField] AudioClip gameplayMusic;
    [SerializeField] AudioClip gameOverSting;          // short one-shot

    const string MUSIC_PARAM = "MusicVol";
    const string SFX_PARAM   = "SFXVol";

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Safety wiring if you forgot in Inspector
        if (!musicSource)   musicSource = gameObject.AddComponent<AudioSource>();
        if (!sfxSource)     sfxSource   = gameObject.AddComponent<AudioSource>();
        if (musicGroup)     musicSource.outputAudioMixerGroup = musicGroup;
        if (sfxGroup)       sfxSource.outputAudioMixerGroup   = sfxGroup;

        musicSource.loop = true;
        musicSource.playOnAwake = false;

        sfxSource.loop = false;
        sfxSource.playOnAwake = false;

        // Start mid-levels to avoid “too loud by default”
        SetMusicVolume(0.5f);
        SetSFXVolume(0.5f);
    }

    // ---- Music control ----
    public void PlayMusic(AudioClip clip)
    {
        if (!clip) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlayMenuMusic()     { PlayMusic(menuMusic); }
    public void PlayGameplayMusic() { PlayMusic(gameplayMusic); }

    public void PlayGameOverSting()
    {
        if (gameOverSting) sfxSource.PlayOneShot(gameOverSting);
    }

    // ---- SFX ----
    public void PlaySFX(AudioClip clip)
    {
        if (clip) sfxSource.PlayOneShot(clip);
    }

    // ---- Volume sliders (UI passes 0..1) ----
    public void SetMusicVolume(float v01)
    {
        float dB = (v01 <= 0.0001f) ? -80f : Mathf.Log10(v01) * 20f;
        mixer.SetFloat(MUSIC_PARAM, dB);
    }

    public void SetSFXVolume(float v01)
    {
        float dB = (v01 <= 0.0001f) ? -80f : Mathf.Log10(v01) * 20f;
        mixer.SetFloat(SFX_PARAM, dB);
    }
}
