using System.Collections;
using UnityEngine;

public class ControladorManualUI : MonoBehaviour
{
    [Header("Partes de la Impresora")]
    public Transform cama;
    public Transform puente;
    public Transform extrusor;

    public float velocidadMovimiento = 0.5f;

    private float destinoX;
    private float destinoY;
    private float destinoZ;

    // Acumulador del Z-Offset aplicado al origen
    private float offsetZActual = 0f;

    // Variables para saber qué dirección mover continuamente
    private int direccionX = 0; // -1, 0, 1
    private int direccionY = 0;
    private int direccionZ = 0;

    // Bloqueo de controles durante nivelación
    public bool estaNivelando = false;

    void Start()
    {
        if (extrusor != null) destinoX = extrusor.position.x;
        if (puente != null) destinoY = puente.position.y;
        if (cama != null) destinoZ = cama.position.z;
    }

    void Update()
    {
        // Si está nivelando, ignoramos los controles manuales
        if (estaNivelando) return;

        float paso = velocidadMovimiento * Time.deltaTime;

        if (direccionX != 0)
        {
            destinoX = Mathf.Clamp(destinoX - (direccionX * paso), -0.11f, 0.11f);
        }
        if (direccionZ != 0)
        {
            destinoZ = Mathf.Clamp(destinoZ + (direccionZ * paso), -0.11f, 0.11f);
        }
        if (direccionY != 0)
        {
            destinoY = Mathf.Clamp(destinoY + (direccionY * paso), -0.005f + offsetZActual, 0.25f);
        }

        MoverPiezas(paso);
    }

    void MoverPiezas(float paso)
    {
        if (extrusor != null)
            extrusor.position = Vector3.MoveTowards(extrusor.position, new Vector3(destinoX, extrusor.position.y, extrusor.position.z), paso);

        if (cama != null)
            cama.position = Vector3.MoveTowards(cama.position, new Vector3(cama.position.x, cama.position.y, destinoZ), paso);

        if (puente != null)
            puente.position = Vector3.MoveTowards(puente.position, new Vector3(puente.position.x, destinoY, puente.position.z), paso);
    }

    public void Boton_AutoHome()
    {
        if (estaNivelando) return;

        destinoX = 0.11f;
        destinoZ = -0.11f;
        destinoY = 0f + offsetZActual;

        DetenerMovimiento();
    }

    // Funciones para presionar y soltar X
    public void PresionarX(int dir) { if (!estaNivelando) direccionX = dir; }
    public void SoltarX() { direccionX = 0; }

    // Funciones para presionar y soltar Y (Cama)
    public void PresionarY(int dir) { if (!estaNivelando) direccionZ = dir; }
    public void SoltarY() { direccionZ = 0; }

    // Funciones para presionar y soltar Z (Puente)
    public void PresionarZ(int dir) { if (!estaNivelando) direccionY = dir; }
    public void SoltarZ() { direccionY = 0; }

    public void EstablecerDestinosDirectos(float x, float y, float z)
    {
        if (estaNivelando) return;
        destinoX = x;
        destinoY = y + offsetZActual;
        destinoZ = z;
        DetenerMovimiento();
    }

    void DetenerMovimiento()
    {
        direccionX = 0;
        direccionY = 0;
        direccionZ = 0;
    }

    // ==========================================
    // SECCIÓN: NIVELACIÓN AUTOMÁTICA
    // ==========================================
    public void IniciarNivelacion()
    {
        if (!estaNivelando)
        {
            StartCoroutine(SecuenciaNivelacion());
        }
    }

    IEnumerator SecuenciaNivelacion()
    {
        estaNivelando = true;
        DetenerMovimiento();

        float alturaSegura = 0.05f + offsetZActual;
        float alturaToque = 0.0f + offsetZActual;

        // 1. Levantar el puente
        yield return StartCoroutine(MoverA(extrusor.position.x, alturaSegura, cama.position.z));

        // 2. Ir al centro de la cama (0, 0)
        yield return StartCoroutine(MoverA(0f, alturaSegura, 0f));
        yield return new WaitForSeconds(0.5f);

        // 3. Puntos 4x4 (CORREGIDO: todos los límites dentro del rango -0.10f a 0.10f)
        Vector2[] puntos = new Vector2[16]
        {
            new Vector2(-0.10f, -0.10f), new Vector2(-0.033f, -0.10f), new Vector2(0.033f, -0.10f), new Vector2(0.10f, -0.10f),
            new Vector2(0.10f, -0.033f), new Vector2(0.033f, -0.033f), new Vector2(-0.033f, -0.033f), new Vector2(-0.10f, -0.033f),
            new Vector2(-0.10f, 0.033f), new Vector2(-0.033f, 0.033f), new Vector2(0.033f, 0.033f), new Vector2(0.10f, 0.033f),
            new Vector2(0.10f, 0.10f), new Vector2(0.033f, 0.10f), new Vector2(-0.033f, 0.10f), new Vector2(-0.10f, 0.10f)
        };

        // 4. Recorrer la matriz
        for (int i = 0; i < puntos.Length; i++)
        {
            yield return StartCoroutine(MoverA(puntos[i].x, alturaSegura, puntos[i].y));
            yield return StartCoroutine(MoverA(puntos[i].x, alturaToque, puntos[i].y));
            yield return new WaitForSeconds(0.2f);
            yield return StartCoroutine(MoverA(puntos[i].x, alturaSegura, puntos[i].y));
        }

        // 5. Regresar a AutoHome
        yield return StartCoroutine(MoverA(0.11f, alturaSegura, -0.11f));
        yield return StartCoroutine(MoverA(0.11f, 0f + offsetZActual, -0.11f));

        destinoX = 0.11f;
        destinoY = 0f + offsetZActual;
        destinoZ = -0.11f;

        estaNivelando = false;
    }

    IEnumerator MoverA(float x, float y, float z)
    {
        destinoX = x; destinoY = y; destinoZ = z;

        while (Mathf.Abs(extrusor.position.x - x) > 0.001f ||
               Mathf.Abs(puente.position.y - y) > 0.001f ||
               Mathf.Abs(cama.position.z - z) > 0.001f)
        {
            float paso = velocidadMovimiento * Time.deltaTime;
            MoverPiezas(paso);
            yield return null;
        }
    }

    public void AplicarOffsetZ(float cambioUnidades)
    {
        offsetZActual += cambioUnidades;
        destinoY = Mathf.Clamp(destinoY + cambioUnidades, -0.005f + offsetZActual, 0.25f);
    }

    public void SincronizarDestinoZ()
    {
        if (puente != null)
        {
            destinoY = puente.position.y;
        }
    }
}