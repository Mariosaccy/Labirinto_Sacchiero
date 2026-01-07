using UnityEngine;

public class cella : MonoBehaviour
{
    // prende i muri
    [SerializeField]
    private GameObject muroSu;

    [SerializeField]
    private GameObject muroGiu;

    [SerializeField]
    private GameObject muroDes;

    [SerializeField]
    private GameObject muroSin;

    public bool _visitato {  get; private set; }
    
    public float dimCella() // da le dimensioni del lato
    {
        Vector3 dimensioni = muroSu.GetComponent<BoxCollider>().center;

        return dimensioni.z*2;
    }

    public void visitato() // cella visitata
    {
        _visitato = true;
    }

    // muri per togliere i 4 muri
    public void togliMuroSu()
    {
        muroSu.SetActive(false);
    }

    public void togliMuroGiu()
    {
        muroGiu.SetActive(false);
    }

    public void togliMuroDes()
    {
        muroDes.SetActive(false);
    }

    public void togliMuroSin()
    {
        muroSin.SetActive(false);
    }

    // metodo più veloce per togliere i muri
    public void togliMuri((int su, int giu, int des, int sin) muri)
    {
        if (muri.su == 0)
        {
            muroSu.SetActive (false);
        }

        if (muri.giu == 0)
        {
            muroGiu.SetActive (false);
        }

        if(muri.des == 0)
        {
            muroDes.SetActive (false);
        }

        if (muri.sin == 0){
            muroSin.SetActive (false);
        }
    }
}
