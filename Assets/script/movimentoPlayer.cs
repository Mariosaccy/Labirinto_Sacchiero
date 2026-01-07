using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))] // prende il Character Controller

public class movimentoPlayer : MonoBehaviour // classe playerMovement
{
    public Animator jammoAnimator; // animator del pesonggio che serve per le animazioni

    // pende i vari parametri
    public float walkSpeed = 6f; // velocità camminata
    public float runSpeed = 12f; // velocità corsa
    public float jumpPower = 7f; // forsa iniziale del salto
    public float gravity = 10f; // gravità
    public float lookSpeed = 2f; // sensibilità del mouse

    private Vector3 moveDirection = Vector3.zero; // tipo di variabile che tiene direzione e velocità del movimento (X:destra/sinistra, Y:su/giu, Z:avanti/indietro)
    private CharacterController characterController; // riferimento al character Controller del player
    private static bool canMove = true; // flag per bloccare il movimento

    public static int livello;
    public static (float x, float y) coordinteFin;

    void Start()
    {
        characterController = GetComponent<CharacterController>(); // prende il character Controller del player

        if (jammoAnimator == null) // se non ha l'animtor
        {
            jammoAnimator = GetComponentInChildren<Animator>(); // prende l'animator del figlio
        }

        if (jammoAnimator == null) // se non riesce a prenderlo
        {
            Debug.LogWarning("Animator non trovato!"); // messaggio in console
        }

        Cursor.lockState = CursorLockMode.Locked; // blocca il mouse al centro
        Cursor.visible = false; // nasconde il cursore
    }

    void Update()
    {
        // calcola se stiamo correndo PRIMA di tutto
        bool isRunning = Input.GetKey(KeyCode.LeftShift); // true se premo shift, quindi vuol dire che sta correndo
        float currentMovementSpeed = isRunning ? runSpeed : walkSpeed; // pende la velocità, se sta correndo quella della corsa, se sta camminando quella della camminata

        if (characterController.isGrounded) // se il personaggio sta toccando terra
        {
            // prendono dei valori da -1 a 1 con WASD
            float horizontal = Input.GetAxis("Horizontal"); // A/D
            float vertical = Input.GetAxis("Vertical"); // W/S

            // sposta la diezione rispetto a dove guarda il giocatore
            Vector3 forward = transform.TransformDirection(Vector3.forward);
            Vector3 right = transform.TransformDirection(Vector3.right);

            // prende le velocità in x e in y
            float curSpeedX = canMove ? currentMovementSpeed * vertical : 0; // se sta fermo 0 sennò moltiplica la velocità per la "direzione" data con WS
            float curSpeedY = canMove ? currentMovementSpeed * horizontal : 0;

            // crea il risultato finale combinando la velocità verso una certa direzione con la dire zione che si ha scelto con il mouse
            Vector3 DirezioneMomentanea = (forward * curSpeedX) + (right * curSpeedY);

            // normlizza per evitare velocità maggiore in diagonale
            if (horizontal != 0 && vertical != 0)
            {
                DirezioneMomentanea = DirezioneMomentanea.normalized * currentMovementSpeed;
            }

            moveDirection = DirezioneMomentanea;

            // salto (una sola volta fino a che non torna a terra)
            if (Input.GetButtonDown("Jump") && canMove) // come GetButtonDown("Jump") si intede la barra spaziatrice (è di default)
            {
                moveDirection.y = jumpPower; // fa saltre il personaggio con la forza data
            }
        }
        else
        {
            moveDirection.y -= gravity * Time.deltaTime; // fa cadere il personaggio, il Time.deltaTime è il tempo tra un frame e l'altro
        }

        // rotazione orizzontale del personaggio (e quindi della camera)
        if (canMove)
        {
            // fa rurotare il personaggio
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0); // rotazione attorno ali assi Quaternion.Euler(x, y, z), x: su/giu, y:destra/sinistra, z:inclinazione
            // moltiplica l'input del mouse con la sensiilità che era stata data all'inizio
        }

        characterController.Move(moveDirection * Time.deltaTime); // muove il personaggio moltiplicando la direzione per il tempo tra un frame e l'altro

        // contolla se il personaggio è arrivato alla fine
        if((transform.position.x - coordinteFin.x < 1.3 && transform.position.x - coordinteFin.x > -1.3) && 
            (transform.position.z - coordinteFin.y < 1.3 && transform.position.z - coordinteFin.y > -1.3))
        {
            finito();
        }

        // controllo animazioni
        if (jammoAnimator != null && jammoAnimator.isInitialized) // se ci sono le animazioni e sono inizializzate
        {
            Vector3 horizontalVelocity = new Vector3(characterController.velocity.x, 0, characterController.velocity.z); // pende la velocità orizontale con x e z

            float currentSpeed = horizontalVelocity.magnitude; // prrende la "lunghezza" del vettore, come fare √(x² + z²)

            // passa i parmetri alle "variabili" delle animazioni
            jammoAnimator.SetFloat("Speed", currentSpeed);
            jammoAnimator.SetBool("IsGrounded", characterController.isGrounded);
            jammoAnimator.SetBool("IsRunning", isRunning);
        }
    }

    public static void finito()
    {
        if(SettingsMenuManager.Tempo > 0) // se il metodo è stato chiamato perchè il tempo è finito salta
        {
            // in base al livello salva
            if (livello == 1)
            {
                PlayerPrefs.SetInt("Livello2Sbloccato", 1); // scrive il valore Livello2Sbloccato nelle preferenze di gioco
            }
            else if (livello == 2)
            {
                PlayerPrefs.SetInt("Livello3Sbloccato", 1);
            }

            PlayerPrefs.Save(); // salva
        }

        SceneManager.LoadScene("MenuScene");
    }

    public static void condizionaGiocatore(bool mov)
    {
        canMove = mov;
    }
}