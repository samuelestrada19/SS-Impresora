using System.Collections;
using System.IO;
using UnityEngine;

public class GCodePlayer : MonoBehaviour
{
    public Transform cama;
    public Transform puente;
    public Transform extrusor;

    public string archivoGCode = "test.gcode";

    public float velocidad = 0.1f;
    public float multiplicadorVelocidad = 1f;

    private bool reproduciendo = false;

    void Update()
    {
        // Iniciar GCode
        if (Input.GetKeyDown(KeyCode.G) && !reproduciendo)
        {
            StartCoroutine(ReproducirGCode());
        }

        // Duplicar velocidad
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            multiplicadorVelocidad *= 2f;
            Debug.Log("Velocidad x" + multiplicadorVelocidad);
        }

        // Reducir velocidad
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            multiplicadorVelocidad /= 2f;

            if (multiplicadorVelocidad < 1f)
                multiplicadorVelocidad = 1f;

            Debug.Log("Velocidad x" + multiplicadorVelocidad);
        }

        // x10
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            multiplicadorVelocidad = 10f;
            Debug.Log("Velocidad x10");
        }

        // x1
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            multiplicadorVelocidad = 1f;
            Debug.Log("Velocidad x1");
        }
    }

    IEnumerator ReproducirGCode()
    {
        reproduciendo = true;

        string ruta = Path.Combine(Application.dataPath, archivoGCode);

        if (!File.Exists(ruta))
        {
            Debug.LogError("No existe: " + ruta);
            reproduciendo = false;
            yield break;
        }

        string[] lineas = File.ReadAllLines(ruta);

        foreach (string linea in lineas)
        {
            string cmd = linea.Trim();

            if (cmd.StartsWith(";") || cmd == "")
                continue;

            yield return StartCoroutine(EjecutarLinea(cmd));
        }

        Debug.Log("GCode terminado");
        reproduciendo = false;
    }

    IEnumerator EjecutarLinea(string linea)
    {
        // HOME
        if (linea.StartsWith("G28"))
        {
            yield return StartCoroutine(
                MoverA(110f, 110f, 0f)
            );

            yield break;
        }

        if (!(linea.StartsWith("G0") || linea.StartsWith("G1")))
            yield break;

        float? x = null;
        float? y = null;
        float? z = null;

        string[] partes = linea.Split(' ');

        foreach (string p in partes)
        {
            if (p.StartsWith("X"))
                x = float.Parse(p.Substring(1));

            if (p.StartsWith("Y"))
                y = float.Parse(p.Substring(1));

            if (p.StartsWith("Z"))
                z = float.Parse(p.Substring(1));
        }

        float actualX = ObtenerXActual();
        float actualY = ObtenerYActual();
        float actualZ = ObtenerZActual();

        yield return StartCoroutine(
            MoverA(
                x ?? actualX,
                y ?? actualY,
                z ?? actualZ
            )
        );
    }

    IEnumerator MoverA(float x, float y, float z)
    {
        // Conversión GCode -> Unity

        float destinoX = Mathf.Lerp(0.11f, -0.11f, x / 220f);
        float destinoZ = Mathf.Lerp(-0.11f, 0.11f, y / 220f);
        float destinoY = Mathf.Lerp(0f, 0.25f, z / 250f);

        while (true)
        {
            Vector3 posE = extrusor.position;
            Vector3 posC = cama.position;
            Vector3 posP = puente.position;

            float paso = velocidad * multiplicadorVelocidad * Time.deltaTime;

            posE.x = Mathf.MoveTowards(
                posE.x,
                destinoX,
                paso
            );

            posC.z = Mathf.MoveTowards(
                posC.z,
                destinoZ,
                paso
            );

            posP.y = Mathf.MoveTowards(
                posP.y,
                destinoY,
                paso
            );

            extrusor.position = posE;
            cama.position = posC;
            puente.position = posP;

            bool listo =
                Mathf.Abs(posE.x - destinoX) < 0.0005f &&
                Mathf.Abs(posC.z - destinoZ) < 0.0005f &&
                Mathf.Abs(posP.y - destinoY) < 0.0005f;

            if (listo)
                break;

            yield return null;
        }
    }

    float ObtenerXActual()
    {
        return Mathf.Lerp(
            0,
            220,
            (0.11f - extrusor.position.x) / 0.22f
        );
    }

    float ObtenerYActual()
    {
        return Mathf.Lerp(
            0,
            220,
            (cama.position.z + 0.11f) / 0.22f
        );
    }

    float ObtenerZActual()
    {
        return Mathf.Lerp(
            0,
            250,
            puente.position.y / 0.25f
        );
    }
}