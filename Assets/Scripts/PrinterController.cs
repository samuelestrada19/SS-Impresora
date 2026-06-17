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
        // EXTRUSOR (X)
        // J = izquierda
        // L = derecha
        // =====================

        if (Input.GetKey(KeyCode.J))
            extrusor.Translate(Vector3.left * velocidad * Time.deltaTime, Space.World);

        if (Input.GetKey(KeyCode.L))
            extrusor.Translate(Vector3.right * velocidad * Time.deltaTime, Space.World);

        // =====================
        // CAMA (Z)
        // I = adelante
        // K = atrás
        // =====================

        if (Input.GetKey(KeyCode.I))
            cama.Translate(Vector3.forward * velocidad * Time.deltaTime, Space.World);

        if (Input.GetKey(KeyCode.K))
            cama.Translate(Vector3.back * velocidad * Time.deltaTime, Space.World);

        // =====================
        // PUENTE (Y)
        // U = subir
        // O = bajar
        // =====================

        if (Input.GetKey(KeyCode.U))
            puente.Translate(Vector3.up * velocidad * Time.deltaTime, Space.World);

        if (Input.GetKey(KeyCode.O))
            puente.Translate(Vector3.down * velocidad * Time.deltaTime, Space.World);

        // =====================
        // HOME
        // =====================

        if (Input.GetKeyDown(KeyCode.H))
        {
            cama.position = Vector3.zero;
            puente.position = Vector3.zero;
            extrusor.position = Vector3.zero;
        }

        // =====================
        // LIMITES
        // =====================

        Vector3 posE = extrusor.position;
        Vector3 posC = cama.position;
        Vector3 posP = puente.position;

        // Extrusor
        posE.x = Mathf.Clamp(posE.x, -0.11f, 0.11f);

        // Cama
        posC.z = Mathf.Clamp(posC.z, -0.11f, 0.11f);

        // Puente
        posP.y = Mathf.Clamp(posP.y, 0f, 0.25f);

        extrusor.position = posE;
        cama.position = posC;
        puente.position = posP;
    }
}