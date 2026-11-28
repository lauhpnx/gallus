using UnityEngine;

public class PulsoGalinha : MonoBehaviour
{
    public float velocidade = 3f;
    public float forca = 0.2f; 
    private Vector3 escalaOriginal;

    void Start()
    {
        escalaOriginal = transform.localScale;
    }

    void Update()
    {
        float onda = (Mathf.Sin(Time.time * velocidade) + 1f) / 2f;
        float fatorY = 1f - onda * forca;

        transform.localScale = new Vector3(
            escalaOriginal.x,                
            escalaOriginal.y * fatorY,        
            escalaOriginal.z
        );
    }
}