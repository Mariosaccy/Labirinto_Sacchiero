using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.DebugUI;

public class generatore : MonoBehaviour
{

    // (su, giu, des, sin) 

    [SerializeField]
    private cella cellaBase;

    public static int xLabirinto;

    public static int yLabirinto;

    private float grandezzaCella;

    private cella[,] Labirinto;

    private (int su, int giu, int des, int sin)[,] MuriCelle;

    private System.Random rand = new System.Random(Environment.TickCount);

    private int xdir, ydir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        CreaLab();

        cellaBase.gameObject.SetActive(false);

        creaLabirinto(0, 0);

        aggiornaGrafica();
    }

    // la mia ricorsione è indiretta
    public void creaLabirinto(int x, int y) // funzione ricorsiva 1
    {
        Labirinto[x, y].visitato();

        trovaCelle(x, y); // andata
        trovaCelle(x, y); // ritorno
    }
    private void trovaCelle(int x, int y) // funzione ricorsiva 2
    {
        // se intorno ci sono celle già occupate o muri esce
        if ((x == xLabirinto - 1 || Labirinto[x + 1, y]._visitato == true) &&
            (x == 0 || Labirinto[x - 1, y]._visitato == true) &&
            (y == yLabirinto - 1 || Labirinto[x, y + 1]._visitato == true) &&
            (y == 0 || Labirinto[x, y - 1]._visitato == true))
        {
            return;
        }

        do // cerca una cella dove può andare, continua a cercarla fino a che non la trova
        {
            xdir = x;
            ydir = y;

            switch (rand.Next(5))
            {
                case 0: // Su
                    if (ydir < yLabirinto - 1)
                        ydir++;
                    break;
                case 1: // giu
                    if (ydir > 0)
                        ydir--;
                    break;
                case 2: // des
                    if (xdir < yLabirinto - 1)
                        xdir++;
                    break;
                case 3: // sin
                    if (xdir > 0)
                        xdir--;
                    break;
            }
        } while ((x == xdir && y == ydir) || Labirinto[xdir, ydir]._visitato == true);

        if (xdir > x) // des
        {
            MuriCelle[x, y].des = 0;
            MuriCelle[xdir, ydir].sin = 0;
        }
        else if (xdir < x) // sin
        {
            MuriCelle[x, y].sin = 0;
            MuriCelle[xdir, ydir].des = 0;
        }
        else if (ydir > y) // su
        {
            MuriCelle[x, y].su = 0;
            MuriCelle[xdir, ydir].giu = 0;
        }
        else if (ydir < y) // giu
        {
            MuriCelle[x, y].giu = 0;
            MuriCelle[xdir, ydir].su = 0;
        }

        creaLabirinto(xdir, ydir);
    }

    private void CreaLab()
    {
        MuriCelle = new (int su, int giu, int des, int sin)[xLabirinto, yLabirinto]; // instanzia la matrice

        Labirinto = new cella[xLabirinto, yLabirinto]; // instanzia la il "campo di gioco"

        grandezzaCella = cellaBase.dimCella(); // prende la grandezza

        for (int i = 0; i < xLabirinto; i++)
        {
            for (int j = 0; j < yLabirinto; j++)
            {
                Labirinto[i, j] = Instantiate(cellaBase, new Vector3(i * grandezzaCella, 0, j * grandezzaCella), Quaternion.identity);
                MuriCelle[i, j] = (1, 1, 1, 1); // assegna ad ogni cella tutti i muri
            }
        }

        movimentoPlayer.coordinteFin = ((xLabirinto - 1) * grandezzaCella, (yLabirinto-1) * grandezzaCella); // passa alla classe movimentoPlayer le coordinate della cella finale
    }

    private void aggiornaGrafica()
    {
        // passa in ogni cella e tiglie i muri che servono
        for(int i = 0;i < xLabirinto; i++)
        {
            for(int j = 0; j < yLabirinto; j++)
            {
                Labirinto[i, j].togliMuri(MuriCelle[i, j]);
            }
        }

        Labirinto[0, 0].togliMuroSin();
        Labirinto[xLabirinto-1, yLabirinto-1].togliMuroDes();
    }

}
