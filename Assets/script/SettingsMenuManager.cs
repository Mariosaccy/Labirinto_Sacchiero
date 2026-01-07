using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : MonoBehaviour
{
    // prende gli elmenti
    [SerializeField]
    public Slider Volume;

    [SerializeField]
    public TMP_Dropdown SceltaCanzone;

    [SerializeField]
    public GameObject menuCanvas;

    [SerializeField]
    public TMP_Text TestoTimer;

    private bool MenuAperto;

    public static float Tempo;

    private void Start() 
    {
        menuCanvas.SetActive(false); // "disattiva" il menu
        MenuAperto = false;

        if (MusicManager.Instance != null) // prende volume e canzone attuale
        {
            Volume.value = MusicManager.Instance.GetCurrentVolume();
            SceltaCanzone.value = 0;
        }
    }

    public void canzoneCambiata() // modifica la canzone
    {
        int i = SceltaCanzone.value;
        MusicManager.Instance.setSong(i);
    }

    public void volumeCambiato() // modifica volume
    {
        float vol = Volume.value;
        MusicManager.Instance.setVolume(vol);
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.M) && !MenuAperto) // Cambiato a GetKeyDown
        {
            apri();
        }
        else if (Input.GetKeyDown(KeyCode.M) && MenuAperto)
        {
            chiudi();
        }

        if (!MenuAperto) // se il giocatore sta giocando
        {
            Tempo -= Time.deltaTime; // toglie il tempo passato

            if (Tempo <= 0) // se il tempo è finito finisce il gioco
            {
                Tempo = 0;

                movimentoPlayer.finito();
            }

            graficaTimer(); // aggiorna il timer 
        }
    }

    private void apri() // metodo per aprire il menu
    {
        menuCanvas.SetActive(true);
        MenuAperto = true;

        Cursor.lockState = CursorLockMode.None; // sblocca il mouse
        Cursor.visible = true; // fa vedere il cursore

        movimentoPlayer.condizionaGiocatore(false);
    }

    private void chiudi() // metodo per chiudere il menu 
    {
        menuCanvas.SetActive(false);
        MenuAperto = false;

        Cursor.lockState = CursorLockMode.Locked; // blocca il mouse
        Cursor.visible = false; // NON fa vedere il cursore

        movimentoPlayer.condizionaGiocatore(true);
    }

    private void graficaTimer() // aggiorna il timer
    {
        int min = Mathf.FloorToInt(Tempo / 60);
        int sec = Mathf.FloorToInt(Tempo % 60);

        TestoTimer.text = $"{min} : {sec}";
    }
}
