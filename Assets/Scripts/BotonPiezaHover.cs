using UnityEngine;
using UnityEngine.EventSystems;

public class BotonPiezaHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("Debe coincidir con el índice en Catalogo Piezas (0, 1, 2, 3)")]
    public int indicePieza = 0;
    public AdministradorImpresionUI administradorImpresion;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (administradorImpresion == null || TooltipPiezaUI.Instancia == null) return;

        var info = administradorImpresion.ObtenerInfoPieza(indicePieza);
        if (info != null)
        {
            TooltipPiezaUI.Instancia.Mostrar(info.nombreArchivoGcode, info.descripcion);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipPiezaUI.Instancia != null)
        {
            TooltipPiezaUI.Instancia.Ocultar();
        }
    }

    // Si el panel se oculta al hacer clic en una pieza, cerramos el tooltip para que no quede flotando
    void OnDisable()
    {
        if (TooltipPiezaUI.Instancia != null)
        {
            TooltipPiezaUI.Instancia.Ocultar();
        }
    }
}