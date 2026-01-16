using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; } // new code 
    
    public AudioSource audioSource;
    public AudioSource backGroundMusic;
    
    private ChainedHashTable<string, AudioClip> sfxTable;

    // Declare the key and AudioClip for checkpoint reached SFX
    [Header("SFX Clips")]
    
    public AudioClip checkpointReachedClip;
    
    public AudioClip RaceWon;

    public AudioClip lapCompleted;

    public AudioClip mouseClick;

    public AudioClip lostTheGame;

    public AudioClip BackGround;
    
    

    void Awake()
    {
        // singleton 
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // new code 
        
        
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        if (backGroundMusic == null)
            backGroundMusic = gameObject.AddComponent<AudioSource>();

        if (sfxTable == null)
            sfxTable = new ChainedHashTable<string, AudioClip>();
    }

    void Start()
    {
        AddSFX("checkpointReached", checkpointReachedClip);
        AddSFX("RaceWon", RaceWon);
        AddSFX("lapCompleted", lapCompleted);
        AddSFX("mouseClick", mouseClick);
        AddSFX("lostTheGame", lostTheGame);
        AddSFX("BackGround", BackGround);

        BackGroundMusic("BackGround");
    }

    public void AddSFX(string key, AudioClip clip)
    {
        sfxTable.Add(key, clip);
    }

    // Plays an SFX by key
    public void PlaySFX(string key)
    {
        AudioClip clip = sfxTable[key];
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning($"SFX '{key}' not found in SFX table.");
        }
    }

    public void BackGroundMusic(string key)
    {
        AudioClip clip = sfxTable[key];
        backGroundMusic.clip = clip;
        backGroundMusic.Play();
    }
}