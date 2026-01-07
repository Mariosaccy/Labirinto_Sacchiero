using Newtonsoft.Json;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None; // sblocca il mouse
        Cursor.visible = true; // fa vedere il cursore

        MusicManager.Instance.PlayMusic(); // fa partire la musica
    }

    
    public void resetLivelli() // se l'utente vuole resetta i progresi
    {
        PlayerPrefs.SetInt("Livello2Sbloccato", 0); // scrive 
        PlayerPrefs.SetInt("Livello3Sbloccato", 0);
        PlayerPrefs.Save(); // salva
    }

    public void ExitGame() // esce dal gioco
    {
        Debug.Log("Esco dal gioco");
        Application.Quit();
    }
}
