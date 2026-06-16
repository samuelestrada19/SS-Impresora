using UnityEngine;

public class PrinterController : MonoBehaviour
{
    public Transform cama;
    public Transform puente;
    public Transform extrusor;

    public float velocidad = 0.2f;

    void Update()
    {
        // =====================
        // EXTRUSOR (X INVERTIDO)
        // =====================

        if (Input.GetKey(KeyCode.A))
            extrusor.Translate(Vector3.right * velocidad * Time.deltaTime);

        if (Input.GetKey(KeyCode.D))
            extrusor.Translate(Vector3.left * velocidad * Time.deltaTime);

        // =====================
        // CAMA (Y)
        // =====================

        if (Input.GetKey(KeyCode.W))
            cama.Translate(Vector3.up * velocidad * Time.deltaTime);

        if (Input.GetKey(KeyCode.S))
            cama.Translate(Vector3.down * velocidad * Time.deltaTime);

        // =====================
        // PUENTE (Z)
        // =====================

        if (Input.GetKey(KeyCode.Q))
            puente.Translate(Vector3.forward * velocidad * Time.deltaTime);

        if (Input.GetKey(KeyCode.E))
            puente.Translate(Vector3.back * velocidad * Time.deltaTime);

        // =====================
        // HOME
        // =====================

        if (Input.GetKeyDown(KeyCode.H))
        {
            cama.localPosition = Vector3.zero;
            puente.localPosition = Vector3.zero;
            extrusor.localPosition = Vector3.zero;
        }

        // =====================
        // IMPRIMIR POSICIONES
        // =====================

        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("===== EXTRUSOR =====");
            Debug.Log("Local: " + extrusor.localPosition);
            Debug.Log("World: " + extrusor.position);

            Debug.Log("===== CAMA =====");
            Debug.Log("Local: " + cama.localPosition);
            Debug.Log("World: " + cama.position);

            Debug.Log("===== PUENTE =====");
            Debug.Log("Local: " + puente.localPosition);
            Debug.Log("World: " + puente.position);
        }
    }
}