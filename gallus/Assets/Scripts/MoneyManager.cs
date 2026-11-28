using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance;

    public int dinheiro = 0;
    public TMP_Text textoDinheiro;
    public GameObject Moeda;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (textoDinheiro == null)
        {
            GameObject obj = GameObject.Find("Textodinheiro");
            if (obj != null) textoDinheiro = obj.GetComponent<TMP_Text>();
        }
        AtualizarTexto();
    }

    public void AdicionarDinheiro(int valor)
    {
        dinheiro += valor;
        AtualizarTexto();
    }

    public bool GastarDinheiro(int valor)
    {
        if (dinheiro >= valor)
        {
            dinheiro -= valor;
            AtualizarTexto();
            return true;
        }

        return false;
    }

    public void AtualizarTexto()
    {
        if (textoDinheiro != null)
        {
            textoDinheiro.text = "$ " + dinheiro;
        }
    }
}