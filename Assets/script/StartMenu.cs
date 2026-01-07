using Newtonsoft.Json;
using System.Collections.Generic;
using TMPro; // per TextMeshPro
using UnityEngine;
using UnityEngine.SceneManagement; // per cambiare scena
using UnityEngine.UI; // per interagire con i Button

public class StartMenu : MonoBehaviour
{
    // prende i bottoni
    [SerializeField]
    public Button bottoneLivello1;

    [SerializeField]
    public Button bottoneLivello2;

    [SerializeField]
    public Button bottoneLivello3;

    public void preparaStartMenu() // prepara il menù
    {
        // il primo lvello è sempre attivvo
        ConfiguraBottone(bottoneLivello1, 1, true);

        // legge dalle prefeenze di gioco e confronta per creare un bool
        bool livello2Sbloccato = PlayerPrefs.GetInt("Livello2Sbloccato") == 1;
        bool livello3Sbloccato = PlayerPrefs.GetInt("Livello3Sbloccato") == 1;


        // per modificare il testo dei bottoni
        ConfiguraBottone(bottoneLivello2, 2, livello2Sbloccato);
        ConfiguraBottone(bottoneLivello3, 3, livello3Sbloccato);
    }

    private void ConfiguraBottone(Button bottone, int numeroLivello, bool sbloccato)
    {
        // trova la Text (TMP) nel bottone per poter modificare il testo
        TextMeshProUGUI testoBottone = bottone.GetComponentInChildren<TextMeshProUGUI>();

        if (sbloccato) // se il livello è sbloccato permette di cliccarlo
        {
            bottone.interactable = true;
            if (testoBottone != null)
            {
                testoBottone.text = "Livello " + numeroLivello;
            }
        }
        else
        {
            bottone.interactable = false;
            if (testoBottone != null)
            {
                testoBottone.text = "BLOCCATO";
            }
        }
    }


    // metodi che vengono chiamati quando vengono cliccati i bottoni
    // mandano i dati necessari alle altre classi

    public void bottone1Cliccato()
    {

        SettingsMenuManager.Tempo = 120;

        movimentoPlayer.livello = 1;

        generatore.xLabirinto = 10;
        generatore.yLabirinto = 10;

        SceneManager.LoadScene("GameScene");
    }

    public void bottone2Cliccato()
    {

        SettingsMenuManager.Tempo = 240;

        movimentoPlayer.livello = 2;

        generatore.xLabirinto = 20;
        generatore.yLabirinto = 20;

        SceneManager.LoadScene("GameScene");
    }

    public void bottone3Cliccato()
    {
        SettingsMenuManager.Tempo = 360;

        movimentoPlayer.livello = 3;

        generatore.xLabirinto = 30;
        generatore.yLabirinto = 30;

        SceneManager.LoadScene("GameScene");
    }
}
