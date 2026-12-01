using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Velocidades de Control")]
    public float velocidadRotacion = 60f;   // Giro horizontal (A / D)
    public float velocidadPitch = 60f;      // Giro vertical (R / F)
    public float velocidadZoom = 2f;        // Zoom (W / S)
    public float velocidadVertical = 1f;    // Desplazar objetivo en Y (E / Q)
    public float velocidadHorizontal = 1f;  // Desplazar objetivo a los lados (Z / C)

    [Header("Límites")]
    public float minPitch = -85f;           // Límite al mirar hacia arriba
    public float maxPitch = 85f;            // Límite al mirar hacia abajo

    [Header("Guardar Posición")]
    public KeyCode teclaGuardar = KeyCode.K;  // Cambiado a K para evitar conflictos con la tecla G
    public KeyCode teclaReset = KeyCode.L;    // Cambiado a L para resetear

    private float angulo = 0f;
    private float pitch = 20f;
    private float distancia = 2f;
    private Vector3 puntoObjetivo = Vector3.zero;

    void Start()
    {
        // 1. Verificar si hay un punto guardado previamente
        if (PlayerPrefs.HasKey("Camara_Guardada"))
        {
            CargarPosicionGuardada();
        }
        else
        {
            // Posición por defecto basada en la posición actual de la cámara
            CalcularDesdeTransformActual();
        }

        ActualizarCamara();
    }

    void Update()
    {
        // ==========================================
        // TECLAS PARA GUARDAR Y RESETEAR VISTA
        // ==========================================
        if (Input.GetKeyDown(teclaGuardar))
        {
            GuardarPosicionActual();
        }

        if (Input.GetKeyDown(teclaReset))
        {
            ResetearPosicion();
        }

        // ==========================================
        // CONTROLES DE MOVIMIENTO DE CÁMARA
        // ==========================================

        // 1. Orbitar Horizontal (A / D)
        if (Input.GetKey(KeyCode.A)) angulo -= velocidadRotacion * Time.deltaTime;
        if (Input.GetKey(KeyCode.D)) angulo += velocidadRotacion * Time.deltaTime;

        // 2. Inclinación / Ángulo Vertical (R / F)
        if (Input.GetKey(KeyCode.R)) pitch += velocidadPitch * Time.deltaTime;
        if (Input.GetKey(KeyCode.F)) pitch -= velocidadPitch * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // 3. Zoom / Distancia (W / S)
        if (Input.GetKey(KeyCode.W)) distancia -= velocidadZoom * Time.deltaTime;
        if (Input.GetKey(KeyCode.S)) distancia += velocidadZoom * Time.deltaTime;
        distancia = Mathf.Clamp(distancia, 0.2f, 20f);

        // 4. Desplazar punto objetivo verticalmente (E / Q)
        if (Input.GetKey(KeyCode.E)) puntoObjetivo.y += velocidadVertical * Time.deltaTime;
        if (Input.GetKey(KeyCode.Q)) puntoObjetivo.y -= velocidadVertical * Time.deltaTime;

        // 5. Desplazar punto objetivo horizontalmente (Z / C)
        if (Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.C))
        {
            float direccionSide = Input.GetKey(KeyCode.Z) ? -1f : 1f;

            Vector3 derechaCamara = transform.right;
            derechaCamara.y = 0f;
            derechaCamara.Normalize();

            puntoObjetivo += derechaCamara * (direccionSide * velocidadHorizontal * Time.deltaTime);
        }

        ActualizarCamara();
    }

    void ActualizarCamara()
    {
        float pitchRad = pitch * Mathf.Deg2Rad;
        float yawRad = angulo * Mathf.Deg2Rad;

        float x = distancia * Mathf.Cos(pitchRad) * Mathf.Sin(yawRad);
        float y = distancia * Mathf.Sin(pitchRad);
        float z = distancia * Mathf.Cos(pitchRad) * Mathf.Cos(yawRad);

        transform.position = puntoObjetivo + new Vector3(x, y, z);
        transform.LookAt(puntoObjetivo);
    }

    // ==========================================
    // LÓGICA DE GUARDADO Y CARGA
    // ==========================================
    public void GuardarPosicionActual()
    {
        PlayerPrefs.SetFloat("Cam_Angulo", angulo);
        PlayerPrefs.SetFloat("Cam_Pitch", pitch);
        PlayerPrefs.SetFloat("Cam_Distancia", distancia);
        PlayerPrefs.SetFloat("Cam_ObjX", puntoObjetivo.x);
        PlayerPrefs.SetFloat("Cam_ObjY", puntoObjetivo.y);
        PlayerPrefs.SetFloat("Cam_ObjZ", puntoObjetivo.z);

        PlayerPrefs.SetInt("Camara_Guardada", 1);
        PlayerPrefs.Save();

        Debug.Log("¡Posición de cámara GUARDADA con éxito!");
    }

    public void CargarPosicionGuardada()
    {
        angulo = PlayerPrefs.GetFloat("Cam_Angulo");
        pitch = PlayerPrefs.GetFloat("Cam_Pitch");
        distancia = PlayerPrefs.GetFloat("Cam_Distancia");

        float x = PlayerPrefs.GetFloat("Cam_ObjX");
        float y = PlayerPrefs.GetFloat("Cam_ObjY");
        float z = PlayerPrefs.GetFloat("Cam_ObjZ");
        puntoObjetivo = new Vector3(x, y, z);

        Debug.Log("Posición de cámara CARGADA desde la última sesión.");
    }

    public void ResetearPosicion()
    {
        PlayerPrefs.DeleteKey("Camara_Guardada");
        CalcularDesdeTransformActual();
        ActualizarCamara();
        Debug.Log("Posición de cámara RESETEADA a los valores iniciales.");
    }

    private void CalcularDesdeTransformActual()
    {
        Vector3 pos = transform.position;
        puntoObjetivo = new Vector3(0f, pos.y, 0f);

        Vector3 offset = pos - puntoObjetivo;
        distancia = offset.magnitude;
        if (distancia < 0.2f) distancia = 2f;

        angulo = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
        pitch = Mathf.Asin(offset.y / distancia) * Mathf.Rad2Deg;
    }
}