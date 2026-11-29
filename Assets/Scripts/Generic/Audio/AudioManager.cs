using UnityEngine;
using UnityEngine.Serialization;

public class AudioManager : MonoBehaviour
{
    // It's best practice to load sound effects as needed throughout.
    // I don't have time for this. I'm gonna be a bad bod and serialize all the sfx.
    // I'm gonna be even a bigger bad boy and make them public, so I can write one method for playing an SFX and allow to reference it by getting the audio clip.

    [Header("Sound effects")]
    public AudioClip SfxTimerTick;
    public AudioClip SfxMatchStart;
    public AudioClip[] SfxWhoosh;
    [FormerlySerializedAs("HitWhoosh")] public AudioClip[] SfxHit;
    public AudioClip SfxPinned;
    [FormerlySerializedAs("EndMatch")] public AudioClip SfxEndMatch;
    public AudioClip SfxLose;
    public AudioClip SfxWin;

    [Header("Music")]
    public AudioClip MusicBattle;

    [Header("References")]
    [SerializeField] private AudioSource[] _sfxAudioSources;
    [SerializeField] private AudioSource _musicAudioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void PlaySfx(AudioClip clip, float volume = 1f, bool randomPitch = false)
    {
        if (clip == null)
        {
            Debug.LogError("AudioManager: PlaySfx called with null audioClip.");
            return;
        }

        AudioSource audioSource = GetAvailableAudioSource(clip, _sfxAudioSources);

        if (audioSource == null)
        {
            Debug.LogWarning("AudioManager: No available audio source to play the SFX. All SFX audio sources are busy.");
            return;
        }
        
        audioSource.clip = clip;
        audioSource.volume = volume;
        float pitch = 1f;
        if (randomPitch)
        {
            pitch = Random.Range(0.95f, 1.05f);
        }
        audioSource.pitch = pitch;
        audioSource.Play();
    }
    
    public void PlayMusic(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogError("AudioManager: PlayMusic called with null audioClip.");
            return;
        }
        
        if (_musicAudioSource.isPlaying && _musicAudioSource.clip == clip)
        {
            Debug.LogWarning("AudioManager: Music is already playing or the same music clip is already set.");
            return;
        }
        
        _musicAudioSource.clip = clip;
        _musicAudioSource.Play();
    }
    
    public void PlayWhooshSound()
    {
        AudioClip whooshSfx = SfxWhoosh[Random.Range(0, SfxWhoosh.Length)];
        PlaySfx(whooshSfx, randomPitch: true);
    }
    
    public void PlayHitSound()
    {
        AudioClip hitSfx = SfxHit[Random.Range(0, SfxHit.Length)];
        PlaySfx(hitSfx, randomPitch: true);
    }

    public void StopSfx()
    {
        foreach (var audioSource in _sfxAudioSources)
        {
            audioSource.Stop();
        }
    }
    
    public void StopMusic()
    {
        _musicAudioSource.Stop();
    }

    private AudioSource GetAvailableAudioSource(AudioClip clip, params AudioSource[] audioSources)
    {
        foreach (var audioSource in audioSources)
        {
            if (!audioSource.isPlaying || audioSource.clip == clip)
            {
                return audioSource;
            }
        }

        return null;
    }
    
    public static AudioManager Instance { get; private set; }
}
