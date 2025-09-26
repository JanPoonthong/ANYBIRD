using UnityEngine;

public class BackgroundMusicManager : MonoBehaviour
{
    [Header("Background Music Settings")]
    [Tooltip("The background music audio clip")]
    public AudioClip backgroundMusic;
    
    [Tooltip("Volume for background music (0.0 to 1.0)")]
    [Range(0f, 1f)]
    public float musicVolume = 0.1f;
    
    [Tooltip("Should the music loop?")]
    public bool loopMusic = true;
    
    [Tooltip("Should music start automatically when game starts?")]
    public bool playOnStart = true;
    
    [Header("Audio Source")]
    private AudioSource audioSource;
    
    void Start()
    {
        // Get or create AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Configure AudioSource for background music
        audioSource.clip = backgroundMusic;
        audioSource.volume = musicVolume;
        audioSource.loop = loopMusic;
        audioSource.playOnAwake = false; // We'll control when to play
        
        // Set priority lower than sound effects
        audioSource.priority = 64; // Lower priority than default (128)
        
        // Start playing if enabled
        if (playOnStart && backgroundMusic != null)
        {
            PlayBackgroundMusic();
        }
    }
    
    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && audioSource != null)
        {
            audioSource.Play();
            Debug.Log("Started playing background music: " + backgroundMusic.name);
        }
        else
        {
            Debug.LogWarning("No background music assigned or AudioSource not found!");
        }
    }
    
    public void StopBackgroundMusic()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
            Debug.Log("Stopped background music");
        }
    }
    
    public void PauseBackgroundMusic()
    {
        if (audioSource != null)
        {
            audioSource.Pause();
            Debug.Log("Paused background music");
        }
    }
    
    public void ResumeBackgroundMusic()
    {
        if (audioSource != null)
        {
            audioSource.UnPause();
            Debug.Log("Resumed background music");
        }
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (audioSource != null)
        {
            audioSource.volume = musicVolume;
        }
    }
    
    public void ChangeBackgroundMusic(AudioClip newMusic)
    {
        if (newMusic != null)
        {
            backgroundMusic = newMusic;
            audioSource.clip = newMusic;
            Debug.Log("Changed background music to: " + newMusic.name);
        }
    }
}
