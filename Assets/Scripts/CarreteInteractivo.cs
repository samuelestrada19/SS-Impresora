using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarreteInteractico : MonoBehaviour
{
    [Header("Coordenadas Exactas de Montaje")]
    public Vector3 posicionMontaje = new Vector3(0.1111f, 0.4749f, -0.1305f);

    [Tooltip("Marcar si prefieres usar la rotación actual del inspector en lugar de una personalizada")]
    public bool usarRotacionInicial = true;
    public Vector3 rotacionPersonalizada = Vector3.zero;

    [Header("Controles")]
    [Tooltip("Tecla para montar o desmontar el carrete instantáneamente")]
    public KeyCode teclaMontar = KeyCode.M;
    public float velocidadArrastre = 15f;
    public float distanciaEncaje = 0.2f; // Distancia para que se conecte solo

    private Rigidbody rb;
    private Camera camaraPrincipal;
    private Quaternion rotacionGuardada;
    private bool estaMontado = true;
    private bool estaSiendoArrastrado = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        camaraPrincipal = Camera.main;

        if (usarRotacionInicial)
        {
            rotacionGuardada = transform.rotation;
        }
        else
        {
            rotacionGuardada = Quaternion.Euler(rotacionPersonalizada);
        }

        MontarEnImpresora();
    }

    void Update()
    {
        // 1. Controles por Teclado (Tecla M)
        if (Input.GetKeyDown(teclaMontar))
        {
            if (estaMontado) SoltarConFisica();
            else MontarEnImpresora();
        }

        // 2. Controles por Mouse (Clic Izquierdo = Botón 0)
        if (Input.GetMouseButtonDown(0))
        {
            if (!estaSiendoArrastrado)
            {
                // PRIMER CLIC: Intentar agarrarlo
                Ray rayo = camaraPrincipal.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(rayo, out RaycastHit hit))
                {
                    if (hit.transform == transform) // Si le diste clic al carrete
                    {
                        AgarrarCarrete();
                    }
                }
            }
            else
            {
                // SEGUNDO CLIC: Intentar colocarlo o dejarlo caer
                if (Vector3.Distance(transform.position, posicionMontaje) < distanciaEncaje)
                {
                    MontarEnImpresora();
                }
                else
                {
                    SoltarConFisica();
                }
            }
        }

        // 3. Si lo tenemos agarrado, que siga al mouse
        if (estaSiendoArrastrado)
        {
            SeguirMovimientoMouse();
        }
    }

    void AgarrarCarrete()
    {
        estaMontado = false;
        estaSiendoArrastrado = true;
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    public void MontarEnImpresora()
    {
        estaSiendoArrastrado = false;
        estaMontado = true;
        rb.isKinematic = true;
        rb.useGravity = false;

        transform.position = posicionMontaje;
        transform.rotation = rotacionGuardada;
    }

    public void SoltarConFisica()
    {
        estaSiendoArrastrado = false;
        estaMontado = false;
        rb.isKinematic = false;
        rb.useGravity = true;
    }

    void SeguirMovimientoMouse()
    {
        if (camaraPrincipal == null) return;

        // Plano invisible a la profundidad exacta del montaje
        Ray rayo = camaraPrincipal.ScreenPointToRay(Input.mousePosition);
        Plane plano = new Plane(-camaraPrincipal.transform.forward, posicionMontaje);

        if (plano.Raycast(rayo, out float distancia))
        {
            Vector3 posicionObjetivo = rayo.GetPoint(distancia);
            transform.position = Vector3.Lerp(transform.position, posicionObjetivo, Time.deltaTime * velocidadArrastre);
        }
    }
}