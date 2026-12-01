using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject panelPrincipal;
    public GameObject panelPreparar;
    public GameObject panelMoverEjes;
    // Agrega más paneles según los necesites

    public void IrAPrincipal()
    {
        panelPrincipal.SetActive(true);
        panelPreparar.SetActive(false);
        panelMoverEjes.SetActive(false);
    }

    public void IrAPreparar()
    {
        panelPrincipal.SetActive(false);
        panelPreparar.SetActive(true);
        panelMoverEjes.SetActive(false);
    }

    public void IrAMoverEjes()
    {
        panelPrincipal.SetActive(false);
        panelPreparar.SetActive(false);
        panelMoverEjes.SetActive(true);
    }
}