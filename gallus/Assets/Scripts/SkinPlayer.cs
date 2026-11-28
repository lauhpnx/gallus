using UnityEngine;

public class SkinPlayer : MonoBehaviour
{
    [Header("Sprites das Galinhas — específicos desta fase")]
    public Sprite spriteNormal;
    public Sprite spriteSkin;
    public Sprite sprite3;
    public Sprite spritefestivo;
    public GalinhaController galinhaController;

    [Header("Ovo de cada skin (opcional)")]
    public GameObject ovoNormal;
    public GameObject ovoSkin;
    public GameObject ovo3;
    public GameObject ovoFestivo;

    [Header("Animação de voar (opcional)")]
    public Sprite[] quadrosNormal;
    public Sprite[] quadrosSkin;
    public Sprite[] quadros3;
    public Sprite[] quadrosFestivo;
    public float tempoPorQuadro = 0.15f;

    public int skinEquipada = 0;

    private SpriteRenderer sr;
    private Sprite[] quadrosAtuais;
    private int quadroAtual;
    private float cronometro;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (galinhaController == null) galinhaController = GetComponent<GalinhaController>();
        AplicarSkinAtual();
    }

    public void EquiparSkin(int idSkin)
    {
        skinEquipada = idSkin;
        AplicarSkinAtual();
    }

    public void AplicarSkinAtual()
    {
        Sprite parado = spriteNormal;
        GameObject ovo = ovoNormal;
        quadrosAtuais = quadrosNormal;
        int tiro = 0;

        switch (skinEquipada)
        {
            case 1:
                parado = spriteSkin;
                ovo = ovoSkin;
                quadrosAtuais = quadrosSkin;
                tiro = 2;
                break;
            case 2:
                parado = sprite3;
                ovo = ovo3;
                quadrosAtuais = quadros3;
                break;
            case 3:
                parado = spritefestivo;
                ovo = ovoFestivo;
                quadrosAtuais = quadrosFestivo;
                tiro = 2;
                break;
        }

        quadroAtual = 0;
        cronometro = 0f;

        if (sr != null)
        {
            if (quadrosAtuais != null && quadrosAtuais.Length > 0) sr.sprite = quadrosAtuais[0];
            else if (parado != null) sr.sprite = parado;
        }

        if (galinhaController != null)
        {
            if (tiro > 0) galinhaController.DefinirTipoDeTiro(tiro);
            if (ovo != null) galinhaController.ovoPrefab = ovo;
        }
    }

    void Update()
    {
        if (quadrosAtuais == null || quadrosAtuais.Length < 2) return;

        cronometro += Time.deltaTime;
        if (cronometro >= tempoPorQuadro)
        {
            cronometro = 0f;
            quadroAtual = (quadroAtual + 1) % quadrosAtuais.Length;
            sr.sprite = quadrosAtuais[quadroAtual];
        }
    }
}