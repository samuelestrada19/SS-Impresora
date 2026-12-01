using UnityEngine;
using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class TooltipPiezaUI : MonoBehaviour
{
    public static TooltipPiezaUI Instancia;

    [Header("Referencias UI del Tooltip")]
    public RectTransform panelTooltip;
    public TextMeshProUGUI txtTitulo;
    public TextMeshProUGUI txtDescripcion;

    [Header("Ajustes de Posición")]
    [Tooltip("Desplazamiento respecto al cursor en unidades del Canvas")]
    public Vector2 offsetPosicion = new Vector2(180f, -40f);
    [Tooltip("Separación hacia el frente en Z para evitar que se encime con el fondo del menú")]
    public float separacionZ = -10f;

    private Canvas canvasPadre;
    private RectTransform rectCanvas;
    private CanvasGroup canvasGroup;
    private bool estaVisible = false;

    void Awake()
    {
        Instancia = this;
        canvasPadre = GetComponentInParent<Canvas>();
        if (canvasPadre != null) rectCanvas = canvasPadre.GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        // Evita que la ventana flotante intercepte el mouse y cause parpadeos
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        Ocultar();
    }

    void Update()
    {
        if (estaVisible)
        {
            ActualizarPosicion();
        }
    }

    public void Mostrar(string titulo, string descripcion)
    {
        if (txtTitulo != null) txtTitulo.text = titulo;
        if (txtDescripcion != null) txtDescripcion.text = descripcion;

        estaVisible = true;
        if (panelTooltip != null) panelTooltip.gameObject.SetActive(true);
        ActualizarPosicion();
    }

    public void Ocultar()
    {
        estaVisible = false;
        if (panelTooltip != null) panelTooltip.gameObject.SetActive(false);
    }

    private void ActualizarPosicion()
    {
        if (rectCanvas == null || panelTooltip == null) return;

        Camera cam = canvasPadre.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : (canvasPadre.worldCamera != null ? canvasPadre.worldCamera : Camera.main);

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectCanvas, Input.mousePosition, cam, out Vector2 puntoLocal))
        {
            panelTooltip.localPosition = new Vector3(
                puntoLocal.x + offsetPosicion.x,
                puntoLocal.y + offsetPosicion.y,
                separacionZ
            );
        }
    }
}