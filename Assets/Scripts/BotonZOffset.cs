using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class BotonZOffset : MonoBehaviour, IPointerClickHandler
{
    [Header("Referencias")]
    public EstadoImpresoraUI estadoUI;
    public TextMeshProUGUI txtValorZOffset;
    public GameObject contenedorBotonesMasMenos;

    [Header("Estado de Edición")]
    public bool enModoEdicion = false;
    public Color colorNormal = Color.white;
    public Color colorEdicion = Color.yellow;

    private TextMeshProUGUI textoBoton;

    void Start()
    {
        textoBoton = GetComponentInChildren<TextMeshProUGUI>();
        if (contenedorBotonesMasMenos != null)
            contenedorBotonesMasMenos.SetActive(false);
    }

    void Update()
    {
        // 1. Actualizar texto en pantalla con el valor guardado
        if (estadoUI != null && txtValorZOffset != null)
        {
            txtValorZOffset.text = $"{estadoUI.zOffset:F2} mm";
        }

        // 2. Control interactivo durante el modo edición
        if (enModoEdicion)
        {
            float rueda = Input.GetAxis("Mouse ScrollWheel");

            if (rueda > 0f)
            {
                estadoUI.AumentarZOffset(); // Sube Z (Aleja boquilla)
            }
            else if (rueda < 0f)
            {
                estadoUI.DisminuirZOffset(); // Baja Z (Acerca boquilla)
            }

            // Confirmar y salir al presionar Clic Central (rueda), Enter o teclado numérico
            if (Input.GetMouseButtonDown(2) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                SalirModoEdicion();
            }
        }
    }

    // Detecta el clic sobre el botón para entrar o salir del modo edición
    public void OnPointerClick(PointerEventData eventData)
    {
        // Si no estábamos editando, entramos a editar
        if (!enModoEdicion)
        {
            ToggleModoEdicion();
        }
        else
        {
            // Si ya estábamos editando y le volvimos a dar clic, fijamos y salimos
            SalirModoEdicion();
        }
    }

    public void ToggleModoEdicion()
    {
        enModoEdicion = !enModoEdicion;

        if (enModoEdicion)
        {
            // Sincroniza la posición destino con la posición física actual del puente
            if (estadoUI != null && estadoUI.controladorManual != null)
            {
                estadoUI.controladorManual.SincronizarDestinoZ();
            }

            if (textoBoton != null) textoBoton.color = colorEdicion;
            if (contenedorBotonesMasMenos != null) contenedorBotonesMasMenos.SetActive(true);
        }
        else
        {
            SalirModoEdicion();
        }
    }

    public void SalirModoEdicion()
    {
        enModoEdicion = false;
        if (textoBoton != null) textoBoton.color = colorNormal;
        if (contenedorBotonesMasMenos != null) contenedorBotonesMasMenos.SetActive(false);
    }
}