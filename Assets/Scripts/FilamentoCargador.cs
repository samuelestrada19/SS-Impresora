using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class FilamentoCargador : MonoBehaviour
{
    [Header("Interacción")]
    [Tooltip("El objeto físico al que le darás clic (El Carrete)")]
    public Transform carreteInteractivo;

    [Header("Puntos de Conexión")]
    public Transform origenCarrete;
    public Transform objetivoExtrusor;
    public Transform puntaHilo;

    [Header("Ruta del Hilo (Guías)")]
    public Transform[] guiasIntermedias;
    public float caidaGravedad = 0.15f;

    [Header("Ajustes Visuales")]
    public float distanciaEncaje = 0.1f;
    public int resolucionPorTramo = 15;

    private LineRenderer linea;
    private bool estaArrastrando = false;
    public bool estaConectado = false;
    private Camera camaraPrincipal;

    void Start()
    {
        linea = GetComponent<LineRenderer>();
        camaraPrincipal = Camera.main;

        if (puntaHilo != null && origenCarrete != null)
        {
            puntaHilo.position = origenCarrete.position;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (!estaConectado && !estaArrastrando)
            {
                Ray rayo = camaraPrincipal.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(rayo, out RaycastHit hit))
                {
                    // Ahora el clic debe chocar con el carrete para iniciar
                    if (hit.transform == carreteInteractivo)
                    {
                        estaArrastrando = true;
                    }
                }
            }
            else if (estaArrastrando)
            {
                if (Vector3.Distance(puntaHilo.position, objetivoExtrusor.position) < distanciaEncaje)
                {
                    ConectarExtrusor();
                }
                else
                {
                    estaArrastrando = false;
                    puntaHilo.position = origenCarrete.position;
                }
            }
        }

        if (estaArrastrando)
        {
            SeguirMovimientoMouse();
        }

        ActualizarRutaSpline();
    }

    void SeguirMovimientoMouse()
    {
        Ray rayo = camaraPrincipal.ScreenPointToRay(Input.mousePosition);
        Plane plano = new Plane(-camaraPrincipal.transform.forward, objetivoExtrusor.position);

        if (plano.Raycast(rayo, out float distancia))
        {
            puntaHilo.position = rayo.GetPoint(distancia);
        }
    }

    void ActualizarRutaSpline()
    {
        if (origenCarrete == null || puntaHilo == null) return;

        List<Vector3> puntosClave = new List<Vector3>();
        puntosClave.Add(origenCarrete.position);

        if (estaConectado)
        {
            if (guiasIntermedias != null)
            {
                foreach (Transform guia in guiasIntermedias)
                {
                    if (guia != null) puntosClave.Add(guia.position);
                }
            }
            puntosClave.Add(objetivoExtrusor.position);
        }
        else
        {
            Vector3 posFinal = puntaHilo.position;
            Vector3 puntoMedio = (origenCarrete.position + posFinal) * 0.5f;
            puntoMedio.y -= caidaGravedad;

            puntosClave.Add(puntoMedio);
            puntosClave.Add(posFinal);
        }

        puntosClave.Insert(0, puntosClave[0]);
        puntosClave.Add(puntosClave[puntosClave.Count - 1]);

        List<Vector3> puntosRender = new List<Vector3>();
        int numTramos = puntosClave.Count - 3;

        for (int i = 0; i < numTramos; i++)
        {
            Vector3 p0 = puntosClave[i];
            Vector3 p1 = puntosClave[i + 1];
            Vector3 p2 = puntosClave[i + 2];
            Vector3 p3 = puntosClave[i + 3];

            int pasos = (i == numTramos - 1) ? resolucionPorTramo + 1 : resolucionPorTramo;

            for (int j = 0; j < pasos; j++)
            {
                float t = j / (float)resolucionPorTramo;
                puntosRender.Add(CalcularCatmullRom(t, p0, p1, p2, p3));
            }
        }

        linea.positionCount = puntosRender.Count;
        linea.SetPositions(puntosRender.ToArray());
    }

    Vector3 CalcularCatmullRom(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        Vector3 a = 2f * p1;
        Vector3 b = p2 - p0;
        Vector3 c = 2f * p0 - 5f * p1 + 4f * p2 - p3;
        Vector3 d = -p0 + 3f * p1 - 3f * p2 + p3;

        return 0.5f * (a + (b * t) + (c * t * t) + (d * t * t * t));
    }

    void ConectarExtrusor()
    {
        estaArrastrando = false;
        estaConectado = true;
        puntaHilo.position = objetivoExtrusor.position;
        puntaHilo.SetParent(objetivoExtrusor);
    }
}