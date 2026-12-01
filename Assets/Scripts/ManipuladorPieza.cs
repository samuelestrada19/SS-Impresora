using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class ManipuladorPieza : MonoBehaviour
{
    [Header("Estado")]
    public bool puedeManipularse = false;

    [Header("Ajustes de Rotación")]
    public float velocidadRotacion = 150f;

    [Header("Ajustes de Inspección (Acercar / Alejar)")]
    [Tooltip("Tecla para acercar/alejar la pieza automáticamente frente a la cámara")]
    public KeyCode teclaInspeccion = KeyCode.F;
    [Tooltip("Distancia a la cámara al activar el modo inspección (en metros)")]
    public float distanciaInspeccion = 0.22f;
    [Tooltip("Distancia mínima permitida respecto a la cámara")]
    public float distanciaMinima = 0.12f;
    [Tooltip("Distancia máxima permitida respecto a la cámara")]
    public float distanciaMaxima = 2.0f;
    [Tooltip("Velocidad al acercar/alejar con teclas U/O o rueda del ratón")]
    public float velocidadZoomManual = 0.6f;
    [Tooltip("Suavizado del movimiento al acercar o alejar")]
    public float suavizadoZoom = 12f;

    private bool estaAgarrado = false;
    private bool yaFueTocado = false;
    private bool enModoInspeccion = false;

    private float zActual;
    private float zObjetivo;
    private float zAntesDeInspeccion;

    private Rigidbody rb;
    private Camera camaraPrincipal;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        camaraPrincipal = Camera.main;

        if (rb != null) rb.isKinematic = true;

        // Evita que las piezas pequeñas (3-7 cm) se corten al acercarlas mucho a la cámara
        if (camaraPrincipal != null && camaraPrincipal.nearClipPlane > 0.05f)
        {
            camaraPrincipal.nearClipPlane = 0.05f;
        }
    }

    void Update()
    {
        if (!puedeManipularse)
        {
            estaAgarrado = false;
            enModoInspeccion = false;
            if (rb != null && !rb.isKinematic) rb.isKinematic = true;
            return;
        }

        if (camaraPrincipal == null) camaraPrincipal = Camera.main;

        if (Input.GetMouseButtonDown(0))
        {
            if (estaAgarrado)
            {
                SoltarPieza();
            }
            else
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

                Ray ray = camaraPrincipal.ScreenPointToRay(Input.mousePosition);
                RaycastHit[] impactos = Physics.RaycastAll(ray);

                foreach (RaycastHit hit in impactos)
                {
                    if (hit.transform == transform || hit.transform.IsChildOf(transform))
                    {
                        AgarrarPieza();
                        break;
                    }
                }
            }
        }

        if (estaAgarrado)
        {
            ControlarDistanciaInspeccion();
            MoverConRaton();
            RotarConTeclas();
        }
    }

    private void AgarrarPieza()
    {
        estaAgarrado = true;
        yaFueTocado = true;
        enModoInspeccion = false;

        if (rb != null) rb.isKinematic = true;

        zActual = camaraPrincipal.WorldToScreenPoint(transform.position).z;
        zObjetivo = zActual;
    }

    private void SoltarPieza()
    {
        estaAgarrado = false;
        enModoInspeccion = false;

        if (rb != null && yaFueTocado)
        {
            rb.isKinematic = false;
        }
    }

    private void ControlarDistanciaInspeccion()
    {
        // 1. Alternar acercamiento rápido con tecla F
        if (Input.GetKeyDown(teclaInspeccion))
        {
            if (!enModoInspeccion)
            {
                zAntesDeInspeccion = zObjetivo;
                zObjetivo = Mathf.Clamp(distanciaInspeccion, distanciaMinima, distanciaMaxima);
                enModoInspeccion = true;
            }
            else
            {
                zObjetivo = zAntesDeInspeccion;
                enModoInspeccion = false;
            }
        }

        // 2. Ajuste fino continuo con teclas U (acercar) / O (alejar) o rueda del ratón
        float cambioProfundidad = 0f;

        if (Input.GetKey(KeyCode.U)) cambioProfundidad -= velocidadZoomManual * Time.deltaTime;
        if (Input.GetKey(KeyCode.O)) cambioProfundidad += velocidadZoomManual * Time.deltaTime;

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            cambioProfundidad -= scroll * (velocidadZoomManual * 0.25f);
        }

        if (Mathf.Abs(cambioProfundidad) > 0.0001f)
        {
            enModoInspeccion = false;
            zObjetivo = Mathf.Clamp(zObjetivo + cambioProfundidad, distanciaMinima, distanciaMaxima);
        }
    }

    private void MoverConRaton()
    {
        zActual = Mathf.Lerp(zActual, zObjetivo, Time.deltaTime * suavizadoZoom);

        Vector3 posicionPantalla = Input.mousePosition;
        posicionPantalla.z = zActual;
        transform.position = camaraPrincipal.ScreenToWorldPoint(posicionPantalla);
    }

    private void RotarConTeclas()
    {
        // Rotación relativa a la vista de la cámara para que siempre gire de forma intuitiva al inspeccionar
        Vector3 ejeHorizontal = camaraPrincipal != null ? camaraPrincipal.transform.up : Vector3.up;
        Vector3 ejeVertical = camaraPrincipal != null ? camaraPrincipal.transform.right : Vector3.right;

        if (Input.GetKey(KeyCode.J)) transform.Rotate(ejeHorizontal, velocidadRotacion * Time.deltaTime, Space.World);
        if (Input.GetKey(KeyCode.L)) transform.Rotate(ejeHorizontal, -velocidadRotacion * Time.deltaTime, Space.World);
        if (Input.GetKey(KeyCode.I)) transform.Rotate(ejeVertical, velocidadRotacion * Time.deltaTime, Space.World);
        if (Input.GetKey(KeyCode.K)) transform.Rotate(ejeVertical, -velocidadRotacion * Time.deltaTime, Space.World);
    }
}