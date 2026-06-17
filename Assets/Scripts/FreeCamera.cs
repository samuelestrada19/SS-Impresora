using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
public float velocidadRotacion = 60f;
public float velocidadZoom = 2f;
public float velocidadVertical = 1f;
public float velocidadPitch = 60f;

private float angulo = 0f;
private float distancia = 2f;
private float altura = 1f;

private float pitch = 0f;

void Start()
{
    Vector3 pos = transform.position;

    distancia = new Vector2(pos.x, pos.z).magnitude;
    altura = pos.y;
    angulo = Mathf.Atan2(pos.x, pos.z) * Mathf.Rad2Deg;

    ActualizarCamara();
}

void Update()
{
    // Orbitar

    if (Input.GetKey(KeyCode.A))
        angulo -= velocidadRotacion * Time.deltaTime;

    if (Input.GetKey(KeyCode.D))
        angulo += velocidadRotacion * Time.deltaTime;

    // Zoom

    if (Input.GetKey(KeyCode.W))
        distancia -= velocidadZoom * Time.deltaTime;

    if (Input.GetKey(KeyCode.S))
        distancia += velocidadZoom * Time.deltaTime;

    // Subir / bajar

    if (Input.GetKey(KeyCode.E))
        altura += velocidadVertical * Time.deltaTime;

    if (Input.GetKey(KeyCode.Q))
        altura -= velocidadVertical * Time.deltaTime;

    // Mirar arriba

    if (Input.GetKey(KeyCode.R))
        pitch -= velocidadPitch * Time.deltaTime;

    // Mirar abajo

    if (Input.GetKey(KeyCode.F))
        pitch += velocidadPitch * Time.deltaTime;

    pitch = Mathf.Clamp(pitch, -80f, 80f);

    distancia = Mathf.Clamp(distancia, 0.2f, 20f);

    ActualizarCamara();
}

void ActualizarCamara()
{
    float x = Mathf.Sin(angulo * Mathf.Deg2Rad) * distancia;
    float z = Mathf.Cos(angulo * Mathf.Deg2Rad) * distancia;

    transform.position = new Vector3(
        x,
        altura,
        z
    );

    transform.LookAt(new Vector3(0f, altura, 0f));

    transform.Rotate(
        transform.right,
        pitch,
        Space.World
    );
}

}
