using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    // crea un'istanza statica di se stesso
    public static MusicManager Instance;

    // prende le canzoni
    [Header("Musiche")]
    public AudioClip Canzone1;
    public AudioClip Canzone2;
    public AudioClip Canzone3;

    private AudioClip CanzoneAttuale;

    [Header("Impostazioni")]
    [Range(0f, 1f)] public float volume = 0.5f;
    public bool playOnStart = true;

    private AudioSource audioSource;

    void Awake() // metodo chiamato all'inizio prima dello Start e anche de lo script è disabilitato
    {
        // Singleton pattern - una sola istanza di musica
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Non distruggere tra le scene

            // prende il componente e se non c'è lo crea lui
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            audioSource.loop = true;
            audioSource.volume = volume;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (playOnStart)
        {
            PlayMusic();
        }
    }

    // METODI PUBBLICI per controllare la musica
    public void PlayMusic()
    {
        if(CanzoneAttuale == null)
        {
            CanzoneAttuale = Canzone1;
        }
        if (audioSource.clip != CanzoneAttuale)
        {
            audioSource.clip = CanzoneAttuale;
            audioSource.Play();
        }
    }

    // cambia il volume
    public void setVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        audioSource.volume = volume;
    }

    // cambia canzone
    public void setSong(int num)
    {
        switch (num) // 0: canzone 1, 1: canzone 2, 2: canzone 3
        {
            case 1:
                CanzoneAttuale = Canzone2;
                break;
            case 2:
                CanzoneAttuale = Canzone3;
                break;
            default:
                CanzoneAttuale = Canzone1;
                break;
        }
        PlayMusic();
    }

    // prende il volume attuale 
    public float GetCurrentVolume()
    {
        return audioSource.volume;
    }

    // prende l'index della canzone attule, se non si trova una canzone mette la prima
    public int GetCurrentSong()
    {
        if(CanzoneAttuale == Canzone2)
        {
            return 1;
        } else if (CanzoneAttuale == Canzone3)
        {
            return 2;
        } else
        {
            return 0;
        }
    }
}