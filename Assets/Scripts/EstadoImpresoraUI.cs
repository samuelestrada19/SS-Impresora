using UnityEngine;
using TMPro;
using System.Collections; // Necesario para las Corutinas (Temporizador de la alerta)

public class EstadoImpresoraUI : MonoBehaviour
{

    [Header("Referencias a Scripts")]
    public ControladorManualUI controladorManual;
    public AdministradorImpresionUI adminImpresion; // <--- Agregamos la referencia al otro script

    // ... (Tus otras variables se quedan igual) ...

    [Header("Efecto Visual Hotend (Rojo Vivo URP)")]
    public Renderer rendererHotend;
    public Color colorFrio = Color.black;
    public Color colorCaliente = new Color(1f, 0.15f, 0f);
    [ColorUsage(true, true)]
    public Color colorEmisionCaliente = new Color(3f, 0.4f, 0f);

    private Material matHotendInstancia;

    [Header("Textos UI - Temperaturas")]
    public TextMeshProUGUI txtTempBoquilla;
    public TextMeshProUGUI txtTempCama;

    [Header("Textos UI - Parámetros")]
    public TextMeshProUGUI txtVelocidad;
    public TextMeshProUGUI txtFlujo;
    public TextMeshProUGUI txtVentilador;
    public TextMeshProUGUI txtZOffset;

    [Header("Textos UI - Coordenadas")]
    public TextMeshProUGUI txtPosX;
    public TextMeshProUGUI txtPosY;
    public TextMeshProUGUI txtPosZ;

    [Header("Seguridad y Alertas")]
    public float tempMinimaExtrusion = 190f; // Límite de seguridad para fundir plástico
    public GameObject panelAlerta;
    public TextMeshProUGUI txtMensajeAlerta;

    [Header("Configuración de Ambiente")]
    public float tempAmbiente = 21f;

    [Header("Valores de Estado Simulados")]
    public float tempBoquillaActual = 21f;
    public float tempBoquillaObjetivo = 0f;
    public float tempCamaActual = 21f;
    public float tempCamaObjetivo = 0f;

    public int porcentajeVelocidad = 100;
    public int porcentajeFlujo = 100;
    public int velocidadVentilador = 0;

    [Header("Velocidad de Calentamiento (Simulada)")]
    public float velocidadCalentarHotend = 5f; // Reducido para que tarde más
    public float velocidadEnfriarHotend = 10f;
    public float velocidadCalentarCama = 2f;  // La cama suele tardar aún más
    public float velocidadEnfriarCama = 3f;

    [Header("Z-Offset (Realista)")]
    public float zOffset = 0.00f;

    void Start()
    {
        tempBoquillaActual = tempAmbiente;
        tempBoquillaObjetivo = 0f;
        tempCamaActual = tempAmbiente;
        tempCamaObjetivo = 0f;

        if (rendererHotend != null)
        {
            matHotendInstancia = rendererHotend.material;
            matHotendInstancia.EnableKeyword("_EMISSION");
        }

        if (panelAlerta != null) panelAlerta.SetActive(false);
    }

    void Update()
    {
        ActualizarTemperaturasUI();
        ActualizarCoordenadasUI();
        ActualizarParametrosUI();
        SimularCalentamiento();
        ActualizarEfectoVisualHotend();
    }

    void ActualizarEfectoVisualHotend()
    {
        if (matHotendInstancia == null) return;

        float factorCalor = Mathf.InverseLerp(tempAmbiente, 240f, tempBoquillaActual);

        Color colorBase = Color.Lerp(colorFrio, colorCaliente, factorCalor);
        matHotendInstancia.SetColor("_BaseColor", colorBase);

        Color emision = Color.Lerp(Color.black, colorEmisionCaliente, factorCalor);
        matHotendInstancia.SetColor("_EmissionColor", emision);
    }

    void ActualizarCoordenadasUI()
    {
        if (controladorManual != null && controladorManual.extrusor != null &&
            controladorManual.cama != null && controladorManual.puente != null)
        {
            float xHome = 0.11f;
            float yHome = -0.11f;
            float zHome = 0.0f;

            float x = Mathf.Abs(controladorManual.extrusor.position.x - xHome) * 1000f;
            float y = Mathf.Abs(controladorManual.cama.position.z - yHome) * 1000f;
            float z = Mathf.Abs(controladorManual.puente.position.y - zHome) * 1000f;

            if (txtPosX != null) txtPosX.text = $"X: {x:F1}";
            if (txtPosY != null) txtPosY.text = $"Y: {y:F1}";
            if (txtPosZ != null) txtPosZ.text = $"Z: {z:F1}";
        }
    }

    void ActualizarTemperaturasUI()
    {
        if (txtTempBoquilla != null)
            txtTempBoquilla.text = $"{Mathf.RoundToInt(tempBoquillaActual)} / {Mathf.RoundToInt(tempBoquillaObjetivo)}";

        if (txtTempCama != null)
            txtTempCama.text = $"{Mathf.RoundToInt(tempCamaActual)} / {Mathf.RoundToInt(tempCamaObjetivo)}";
    }

    void ActualizarParametrosUI()
    {
        if (txtVelocidad != null) txtVelocidad.text = $"{porcentajeVelocidad}%";
        if (txtFlujo != null) txtFlujo.text = $"{porcentajeFlujo}%";
        if (txtVentilador != null) txtVentilador.text = $"{velocidadVentilador}";
        if (txtZOffset != null) txtZOffset.text = $"Z: {zOffset:F2}";
    }

    void SimularCalentamiento()
    {
        float metaRealHotend = (tempBoquillaObjetivo <= 0f) ? tempAmbiente : tempBoquillaObjetivo;
        float velHotend = (tempBoquillaActual < metaRealHotend) ? velocidadCalentarHotend : velocidadEnfriarHotend;
        tempBoquillaActual = Mathf.MoveTowards(tempBoquillaActual, metaRealHotend, velHotend * Time.deltaTime);

        float metaRealCama = (tempCamaObjetivo <= 0f) ? tempAmbiente : tempCamaObjetivo;
        float velCama = (tempCamaActual < metaRealCama) ? velocidadCalentarCama : velocidadEnfriarCama;
        tempCamaActual = Mathf.MoveTowards(tempCamaActual, metaRealCama, velCama * Time.deltaTime);
    }

    // ==========================================
    // SISTEMA DE SEGURIDAD E IMPRESIÓN
    // ==========================================

    public void IntentarImprimir()
    {
        if (tempBoquillaActual >= tempMinimaExtrusion)
        {
            IniciarImpresionReal();
        }
        else
        {
            MostrarAlerta("La temperatura actual de la cama y la boquilla es demasiado baja");
        }
    }

    void IniciarImpresionReal()
    {
        if (panelAlerta != null) panelAlerta.SetActive(false);
        Debug.Log("Temperatura correcta. Abriendo menú de impresión...");

        // Aquí le damos permiso a tu administrador original para que haga su trabajo
        if (adminImpresion != null)
        {
            adminImpresion.Boton_AbrirMenuImprimir();
        }
    }
    public void MostrarAlerta(string mensaje)
    {
        if (panelAlerta != null)
        {
            panelAlerta.SetActive(true);
            if (txtMensajeAlerta != null) txtMensajeAlerta.text = mensaje;

            StopAllCoroutines();
            StartCoroutine(OcultarAlertaDespuesDeTiempo(4f)); // La alerta dura 4 segundos
        }
    }

    IEnumerator OcultarAlertaDespuesDeTiempo(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        if (panelAlerta != null) panelAlerta.SetActive(false);
    }

    // ==========================================
    // CONTROLES EXTERNOS
    // ==========================================

    public void PrecalentarPLA()
    {
        tempBoquillaObjetivo = 200f;
        tempCamaObjetivo = 60f;
    }

    public void PrecalentarABS()
    {
        tempBoquillaObjetivo = 240f;
        tempCamaObjetivo = 100f;
    }

    public void Enfriar()
    {
        tempBoquillaObjetivo = 0f;
        tempCamaObjetivo = 0f;
    }

    public void AumentarZOffset()
    {
        ModificarZOffset(0.05f);
    }

    public void DisminuirZOffset()
    {
        ModificarZOffset(-0.05f);
    }

    private void ModificarZOffset(float cambio)
    {
        float nuevoZOffset = zOffset + cambio;

        if (nuevoZOffset > 0.50f) nuevoZOffset = 0.50f;
        if (nuevoZOffset < -5.00f) nuevoZOffset = -5.00f;

        float diferencia = nuevoZOffset - zOffset;

        if (Mathf.Abs(diferencia) > 0.0001f)
        {
            zOffset = nuevoZOffset;

            if (controladorManual != null)
            {
                controladorManual.AplicarOffsetZ(diferencia / 1000f);
            }
        }
    }
}