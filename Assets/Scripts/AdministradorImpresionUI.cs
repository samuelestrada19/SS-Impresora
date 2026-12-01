using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class AdministradorImpresionUI : MonoBehaviour
{
    public enum EjeCrecimiento { EjeZ, EjeY }

    [System.Serializable]
    public class PiezaImprimible
    {
        [Tooltip("Nombre que se mostrará en pantalla durante la impresión")]
        public string nombreArchivoGcode = "Pieza.gcode";

        [TextArea(2, 4)]
        [Tooltip("Descripción que aparecerá en la ventana flotante al pasar el cursor")]
        public string descripcion = "Descripción de la pieza.";

        [Tooltip("Objeto 3D de la pieza en la jerarquía (hijo de cama .001)")]
        public GameObject objetoPieza;

        [Tooltip("Eje local en el que crece verticalmente esta pieza")]
        public EjeCrecimiento ejeVertical = EjeCrecimiento.EjeZ;

        [Tooltip("Déjalo en 0 para usar el Tiempo De Impresión general (10s)")]
        public float tiempoPersonalizado = 0f;

        [Header("Anulación Manual (Opcional)")]
        public bool usarAreaManual = false;
        public float centroX = 0f;
        public float centroZ = 0f;
        public float ladoX = 0.03f;
        public float ladoZ = 0.03f;

        [HideInInspector] public Vector3 escalaOriginal;
        [HideInInspector] public Vector3 posicionOriginal;
        [HideInInspector] public Quaternion rotacionOriginal;
    }

    [Header("Catálogo de Piezas Imprimibles")]
    public List<PiezaImprimible> catalogoPiezas = new List<PiezaImprimible>();

    [Header("Calibración Automática del Área de Rebote")]
    [Tooltip("Porcentaje del ancho/largo de la pieza (súbelo a 1.3 - 1.6 si a alta velocidad el cabezal no alcanza las orillas)")]
    [Range(0.2f, 2.5f)]
    public float factorCoberturaArea = 0.90f;
    [Tooltip("Ajuste fino en X si la punta de la boquilla tiene un desfase constante")]
    public float offsetCalibracionX = 0f;
    [Tooltip("Ajuste fino en Z si la punta de la boquilla tiene un desfase constante")]
    public float offsetCalibracionZ = 0f;
    [Tooltip("Actívalo si el desplazamiento en profundidad (adelante/atrás) va en sentido opuesto")]
    public bool invertirEjeZ = false;

    [Header("Velocidad y Tiempos de Impresión")]
    public float tiempoDeImpresion = 10f;
    [Tooltip("Tiempo en segundos que tarda en aparecer la pieza tras presionar el botón")]
    public float retrasoAparicionPieza = 0.5f;
    [Tooltip("Velocidad lineal del cabezal en m/s")]
    public float velocidadBarridoLineal = 0.45f;
    [Tooltip("Proporción de avance en profundidad (Z) respecto al barrido lateral (X)")]
    [Range(0.05f, 1.5f)]
    public float relacionAvanceZ = 0.90f;

    [Header("Efecto Visual - Carrete")]
    public Transform carreteTransform;
    public float velocidadRotacionCarrete = 15f;
    public float frecuenciaRetraccion = 8f;
    public float intensidadRetraccion = 15f;

    [Header("Referencias UI - Paneles")]
    public GameObject panelPrincipal;
    public GameObject panelListaArchivos;
    public GameObject panelEstadoFijo;

    [Header("Scripts de Soporte")]
    public ControladorManualUI controladorManual;
    public EstadoImpresoraUI estadoUI;

    [Header("Validación de Filamento")]
    public FilamentoCargador filamentoCargador;

    [Header("Simulación de Progreso")]
    public GameObject panelProgreso;
    public Slider sliderProgreso;
    public TextMeshProUGUI txtProgreso;
    public TextMeshProUGUI txtTituloProgreso;

    [Header("Ejes (Límites Físicos)")]
    public float limiteNegativoX = 0.11f;
    public float limitePositivoY_Cama = 0.11f;
    public float margenSeguridad10mm = 0.01f;

    public bool estaImprimiendo = false;
    private PiezaImprimible piezaActual;
    private Vector3 ultimoObjetivoDebug;

    void Start()
    {
        foreach (PiezaImprimible pieza in catalogoPiezas)
        {
            if (pieza.objetoPieza != null)
            {
                pieza.escalaOriginal = pieza.objetoPieza.transform.localScale;
                pieza.posicionOriginal = pieza.objetoPieza.transform.localPosition;
                pieza.rotacionOriginal = pieza.objetoPieza.transform.localRotation;
                pieza.objetoPieza.SetActive(false);
            }
        }

        if (panelListaArchivos != null) panelListaArchivos.SetActive(false);
        if (panelProgreso != null) panelProgreso.SetActive(false);
    }

    public void Boton_AbrirMenuImprimir()
    {
        if (panelListaArchivos != null) panelListaArchivos.SetActive(true);
        if (panelPrincipal != null) panelPrincipal.SetActive(false);
    }

    public void Boton_RegresarMenuPrincipal()
    {
        if (panelListaArchivos != null) panelListaArchivos.SetActive(false);
        if (panelPrincipal != null) panelPrincipal.SetActive(true);
    }

    public void SeleccionarPiezaLaminada()
    {
        SeleccionarPiezaPorIndice(0);
    }

    public void SeleccionarPiezaPorIndice(int indice)
    {
        if (estaImprimiendo) return;

        if (indice < 0 || indice >= catalogoPiezas.Count || catalogoPiezas[indice].objetoPieza == null)
        {
            Debug.LogWarning("Índice de pieza inválido o sin GameObject asignado.");
            return;
        }

        if (filamentoCargador != null && !filamentoCargador.estaConectado)
        {
            if (estadoUI != null) estadoUI.MostrarAlerta("Error: Aún no se ha cargado el filamento");
            return;
        }

        if (piezaActual != null && piezaActual.objetoPieza != null)
        {
            piezaActual.objetoPieza.SetActive(false);
        }

        piezaActual = catalogoPiezas[indice];

        if (panelListaArchivos != null) panelListaArchivos.SetActive(false);
        if (panelPrincipal != null) panelPrincipal.SetActive(false);
        if (panelEstadoFijo != null) panelEstadoFijo.SetActive(false);

        if (estadoUI != null) estadoUI.PrecalentarPLA();

        estaImprimiendo = true;
        StartCoroutine(RutinaImprimir(piezaActual));
    }

    public PiezaImprimible ObtenerInfoPieza(int indice)
    {
        if (indice >= 0 && indice < catalogoPiezas.Count)
            return catalogoPiezas[indice];
        return null;
    }

    private IEnumerator RutinaImprimir(PiezaImprimible pieza)
    {
        GameObject obj = pieza.objetoPieza;
        Vector3 escalaOrig = pieza.escalaOriginal;

        // 1. Restaurar estado original oculto para medir dimensiones reales
        obj.SetActive(false);
        obj.transform.localPosition = pieza.posicionOriginal;
        obj.transform.localRotation = pieza.rotacionOriginal;
        obj.transform.localScale = escalaOrig;

        // 2. Calcular límites reales en metros (X, Z) y altura (Y)
        CalcularLimitesPieza(pieza, out float minX, out float maxX, out float minZ, out float maxZ, out float alturaFinal);

        float centroPiezaX = (minX + maxX) * 0.5f;
        float centroPiezaZ = (minZ + maxZ) * 0.5f;
        float anchoX = Mathf.Max(0.005f, maxX - minX);
        float largoZ = Mathf.Max(0.005f, maxZ - minZ);

        // Frecuencia adaptada al tamaño de cada pieza para asegurar recorrido de extremo a extremo
        float frecuenciaX = velocidadBarridoLineal / anchoX;
        float frecuenciaZ = (velocidadBarridoLineal * relacionAvanceZ) / largoZ;

        // 3. Mostrar UI en 0% y posicionar el cabezal en el inicio de la pieza
        if (panelProgreso != null) panelProgreso.SetActive(true);
        if (txtTituloProgreso != null) txtTituloProgreso.text = "Imprimiendo: " + pieza.nombreArchivoGcode;
        if (sliderProgreso != null) sliderProgreso.value = 0f;
        if (txtProgreso != null) txtProgreso.text = "0%";

        if (controladorManual != null)
        {
            controladorManual.EstablecerDestinosDirectos(minX, 0f, minZ);
        }

        // 4. Retraso de 0.5s antes de hacer visible la pieza
        if (retrasoAparicionPieza > 0f)
        {
            yield return new WaitForSeconds(retrasoAparicionPieza);
        }

        // 5. Preparar físicas y aplastar pieza en su eje vertical
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        ManipuladorPieza manipulador = obj.GetComponent<ManipuladorPieza>();
        if (manipulador != null) manipulador.puedeManipularse = false;

        AplicarEscalaProgreso(obj.transform, escalaOrig, 0.001f, pieza.ejeVertical);
        obj.SetActive(true);

        float duracion = pieza.tiempoPersonalizado > 0f ? pieza.tiempoPersonalizado : tiempoDeImpresion;
        if (duracion <= 0.1f) duracion = 10f;

        float tiempoPasado = 0f;

        // 6. Ciclo de impresión
        while (tiempoPasado < duracion)
        {
            tiempoPasado += Time.deltaTime;
            float progreso = Mathf.Clamp01(tiempoPasado / duracion);

            if (sliderProgreso != null) sliderProgreso.value = progreso;
            if (txtProgreso != null) txtProgreso.text = Mathf.RoundToInt(progreso * 100f) + "%";

            AplicarEscalaProgreso(obj.transform, escalaOrig, progreso, pieza.ejeVertical);

            if (carreteTransform != null)
            {
                float impulsoRetraccion = Mathf.Cos(Time.time * frecuenciaRetraccion) * intensidadRetraccion;
                float velocidadNeto = -velocidadRotacionCarrete + impulsoRetraccion;
                carreteTransform.Rotate(0, velocidadNeto * Time.deltaTime, 0, Space.Self);
            }

            if (controladorManual != null)
            {
                float tX = Mathf.PingPong(tiempoPasado * frecuenciaX, 1f);
                float movX = Mathf.Lerp(minX, maxX, tX);

                float tZ = Mathf.PingPong(tiempoPasado * frecuenciaZ, 1f);
                float movZ = Mathf.Lerp(minZ, maxZ, tZ);

                float alturaCabezal = alturaFinal * progreso;

                ultimoObjetivoDebug = new Vector3(movX, alturaCabezal, movZ);
                controladorManual.EstablecerDestinosDirectos(movX, alturaCabezal, movZ);
            }

            yield return null;
        }

        // 7. Finalizar
        obj.transform.localScale = escalaOrig;

        if (panelProgreso != null) panelProgreso.SetActive(false);
        if (panelPrincipal != null) panelPrincipal.SetActive(true);
        if (panelEstadoFijo != null) panelEstadoFijo.SetActive(true);

        estaImprimiendo = false;
        MoverEjesALimitesConControlador(alturaFinal);

        if (manipulador != null) manipulador.puedeManipularse = true;
    }

    private void CalcularLimitesPieza(PiezaImprimible pieza, out float minX, out float maxX, out float minZ, out float maxZ, out float alturaFinal)
    {
        GameObject obj = pieza.objetoPieza;
        BoxCollider box = obj.GetComponentInChildren<BoxCollider>(true);
        MeshFilter meshFilter = obj.GetComponentInChildren<MeshFilter>(true);

        if (pieza.usarAreaManual || (box == null && (meshFilter == null || meshFilter.sharedMesh == null)))
        {
            float cX = pieza.centroX + offsetCalibracionX;
            float cZ = (invertirEjeZ ? -pieza.centroZ : pieza.centroZ) + offsetCalibracionZ;
            float halfX = (pieza.ladoX * factorCoberturaArea) * 0.5f;
            float halfZ = (pieza.ladoZ * factorCoberturaArea) * 0.5f;

            minX = cX - halfX;
            maxX = cX + halfX;
            minZ = cZ - halfZ;
            maxZ = cZ + halfZ;
            alturaFinal = 0.05f;
            return;
        }

        // Obtener centro y tamaño local ya sea del BoxCollider o directamente de la malla
        Transform refTransform = box != null ? box.transform : meshFilter.transform;
        Vector3 localCenter = box != null ? box.center : meshFilter.sharedMesh.bounds.center;
        Vector3 localSize = box != null ? box.size : meshFilter.sharedMesh.bounds.size;

        Transform cama = obj.transform.parent;
        Vector3 half = localSize * 0.5f;

        Vector3 minRelCama = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        Vector3 maxRelCama = new Vector3(float.MinValue, float.MinValue, float.MinValue);

        // Proyectar las 8 esquinas en coordenadas de mundo relativas a la posición de la cama
        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = -1; y <= 1; y += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 esquinaLocal = localCenter + Vector3.Scale(half, new Vector3(x, y, z));
                    Vector3 esquinaMundo = refTransform.TransformPoint(esquinaLocal);
                    Vector3 offsetMundo = cama != null ? (esquinaMundo - cama.position) : esquinaMundo;

                    minRelCama = Vector3.Min(minRelCama, offsetMundo);
                    maxRelCama = Vector3.Max(maxRelCama, offsetMundo);
                }
            }
        }

        alturaFinal = Mathf.Max(0.005f, maxRelCama.y - minRelCama.y);

        float centroRealX = ((minRelCama.x + maxRelCama.x) * 0.5f) + offsetCalibracionX;
        float centroRawZ = (minRelCama.z + maxRelCama.z) * 0.5f;
        float centroRealZ = (invertirEjeZ ? -centroRawZ : centroRawZ) + offsetCalibracionZ;

        float anchoRealX = (maxRelCama.x - minRelCama.x) * factorCoberturaArea;
        float largoRealZ = (maxRelCama.z - minRelCama.z) * factorCoberturaArea;

        minX = centroRealX - (anchoRealX * 0.5f);
        maxX = centroRealX + (anchoRealX * 0.5f);
        minZ = centroRealZ - (largoRealZ * 0.5f);
        maxZ = centroRealZ + (largoRealZ * 0.5f);
    }

    private void AplicarEscalaProgreso(Transform objetivo, Vector3 escalaOrig, float progreso, EjeCrecimiento eje)
    {
        if (eje == EjeCrecimiento.EjeZ)
        {
            float nuevaZ = Mathf.Max(0.001f, escalaOrig.z * progreso);
            objetivo.localScale = new Vector3(escalaOrig.x, escalaOrig.y, nuevaZ);
        }
        else
        {
            float nuevaY = Mathf.Max(0.001f, escalaOrig.y * progreso);
            objetivo.localScale = new Vector3(escalaOrig.x, nuevaY, escalaOrig.z);
        }
    }

    void MoverEjesALimitesConControlador(float alturaPieza)
    {
        if (controladorManual == null) return;
        float alturaSegura = alturaPieza + margenSeguridad10mm;
        controladorManual.EstablecerDestinosDirectos(limiteNegativoX, alturaSegura, limitePositivoY_Cama);
    }

    void OnDrawGizmosSelected()
    {
        if (catalogoPiezas == null) return;

        Gizmos.color = Color.cyan;
        foreach (PiezaImprimible pieza in catalogoPiezas)
        {
            if (pieza.objetoPieza == null) continue;

            BoxCollider box = pieza.objetoPieza.GetComponentInChildren<BoxCollider>(true);
            if (box != null)
            {
                Gizmos.matrix = box.transform.localToWorldMatrix;
                Gizmos.DrawWireCube(box.center, new Vector3(box.size.x * factorCoberturaArea, box.size.y, box.size.z * factorCoberturaArea));
            }
        }

        if (estaImprimiendo && piezaActual != null && piezaActual.objetoPieza != null && piezaActual.objetoPieza.transform.parent != null)
        {
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.color = Color.yellow;
            Vector3 posCama = piezaActual.objetoPieza.transform.parent.position;
            Gizmos.DrawSphere(posCama + ultimoObjetivoDebug, 0.004f);
        }
    }
}