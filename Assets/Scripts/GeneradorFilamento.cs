using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class GeneradorFilamento : MonoBehaviour
{
    [Header("Referencias a otros scripts")]
    public FilamentoCargador filamentoCargador;
    public EstadoImpresoraUI estadoUI;

    [Header("Referencias")]
    public GameObject prefabGota;
    public Transform puntaBoquilla;

    [HideInInspector] public float tasaExtrusion;
    [HideInInspector] public float fuerzaCaida;
    [HideInInspector] public float tiempoDestruccion;

    private bool extruyendo = false;
    private List<GameObject> gotasActivas = new List<GameObject>();
    private LineRenderer tuboVisual;

    void Awake()
    {
        tasaExtrusion = 0.1f;    // 10 gotas por segundo (fluido sin atascos)
        fuerzaCaida = 0.03f;     // Velocidad lenta de caída constante 
        tiempoDestruccion = 15f; // Tiempo de vida largo para ver la montaña
    }

    void Start()
    {
        tuboVisual = GetComponent<LineRenderer>();
        if (tuboVisual != null) tuboVisual.positionCount = 0;
    }

    void Update()
    {
        gotasActivas.RemoveAll(g => g == null);

        if (tuboVisual != null)
        {
            tuboVisual.positionCount = gotasActivas.Count;
            for (int i = 0; i < gotasActivas.Count; i++)
            {
                tuboVisual.SetPosition(i, gotasActivas[i].transform.position);
            }
        }
    }

    public void IniciarExtrusion()
    {
        if (filamentoCargador != null && !filamentoCargador.estaConectado)
        {
            if (estadoUI != null) estadoUI.MostrarAlerta("Error: Aún no se ha cargado el filamento");
            return;
        }

        if (prefabGota == null || puntaBoquilla == null) return;

        foreach (var g in gotasActivas) { if (g != null) Destroy(g); }
        gotasActivas.Clear();

        extruyendo = true;
        StartCoroutine(RutinaDisparoContinuo());
    }

    public void DetenerExtrusion()
    {
        extruyendo = false;
    }

    private IEnumerator RutinaDisparoContinuo()
    {
        while (extruyendo)
        {
            // Dispersión minúscula para que no caigan en una torre matemáticamente perfecta y se caigan a los lados
            Vector3 offsetDisparo = new Vector3(
                Random.Range(-0.0004f, 0.0004f),
                0,
                Random.Range(-0.0004f, 0.0004f)
            );

            GameObject gota = Instantiate(prefabGota, puntaBoquilla.position + offsetDisparo, Quaternion.identity);
            gotasActivas.Add(gota);
            Destroy(gota, tiempoDestruccion);

            Rigidbody rb = gota.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Disparamos una corrutina independiente para vigilar esta gota específica
                StartCoroutine(VigilarCaidaYAcumulacion(rb));
            }

            yield return new WaitForSeconds(tasaExtrusion);
        }
    }

    // EL TRUCO QUE SUGERISTE: Cambio de físicas al tocar la cama
    private IEnumerator VigilarCaidaYAcumulacion(Rigidbody rb)
    {
        // 1. FASE DE CAÍDA LIBRE CONTROLADA
        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;

        // Le damos la velocidad fija hacia abajo
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, -fuerzaCaida, rb.linearVelocity.z);

        // Pequeño tiempo de gracia para que salga de la boquilla sin falsos positivos de choque
        yield return new WaitForSeconds(0.15f);

        // 2. MONITOREO DE IMPACTO
        // Mientras la velocidad en Y siga siendo negativa (cayendo), esperamos.
        // Si choca con la cama, el motor físico frena la gota y la velocidad se vuelve ~0.
        while (rb != null && rb.linearVelocity.y < -fuerzaCaida * 0.5f)
        {
            yield return null; // Pausa hasta el siguiente frame
        }

        // 3. FASE DE ACUMULACIÓN (Tocó la cama o la montañita)
        if (rb != null)
        {
            // ¡REACTIVAMOS LA GRAVEDAD NORMAL!
            rb.useGravity = true;
            rb.linearDamping = 1f;   // Fricción normal para que se apile bonito

            // Engordamos un poquito la gota al asentarse para que la acumulación sea muy visible
            rb.transform.localScale = new Vector3(0.003f, 0.003f, 0.003f);
        }
    }
}