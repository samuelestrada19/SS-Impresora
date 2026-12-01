using UnityEngine;

public class AutoDestruir : MonoBehaviour
{
    public float tiempoVida = 5f; // Segundos antes de eliminarse de la escena

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }
}
