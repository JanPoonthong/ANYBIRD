using UnityEngine;

public class AutoPlayBackgroundMusic : MonoBehaviour
{
    [Header("Auto Setup Background Music")]
    [Tooltip("Name of the background music file")]
    public string musicFileName = "background-music";
    
    [Tooltip("Volume for background music")]
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;
    
    void Start()
    {
        // Find the background music file
        AudioClip backgroundMusic = Resources.Load<AudioClip>("Sounds/" + musicFileName);
        
        if (backgroundMusic != null)
        {
            // Create AudioSource if it doesn't exist
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            
            // Configure and play
            audioSource.clip = backgroundMusic;
            audioSource.volume = musicVolume;
            audioSource.loop = true;
            audioSource.priority = 64; // Lower priority than sound effects
            audioSource.Play();
            
            Debug.Log("Auto-playing background music: " + backgroundMusic.name);
        }
        else
        {
            Debug.LogWarning("Could not find background music file: " + musicFileName);
        }
    }
}
