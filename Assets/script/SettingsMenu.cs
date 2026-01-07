using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    // prende gli elementi
    [SerializeField]
    public Slider Volume;

    [SerializeField]
    public TMP_Dropdown SceltaCanzone;

    private void Start()
    {
        // all'inizio da il volume attuale e la canzone che sta andaando adesso
        Volume.value = MusicManager.Instance.GetCurrentVolume();

        SceltaCanzone.value = MusicManager.Instance.GetCurrentSong(); 
    }

    public void canzoneCambiata() // metodo per cambiare canzone
    {
        int i = SceltaCanzone.value;
        MusicManager.Instance.setSong(i);
    }

    public void volumeCambiato() // meodo per modificare il volume
    {
        float vol = Volume.value;
        MusicManager.Instance.setVolume(vol);
    }
}