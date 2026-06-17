using UnityEngine;

public class GCodeConsole : MonoBehaviour
{
    public Transform cama;
    public Transform puente;
    public Transform extrusor;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            ExecuteGCode("G0 X0 Y0 Z0");

        if (Input.GetKeyDown(KeyCode.Alpha2))
            ExecuteGCode("G0 X110 Y110 Z125");

        if (Input.GetKeyDown(KeyCode.Alpha3))
            ExecuteGCode("G0 X220 Y220 Z250");

        if (Input.GetKeyDown(KeyCode.Alpha4))
            ExecuteGCode("G28");
    }

    void ExecuteGCode(string line)
    {
        // HOME
        if (line.StartsWith("G28"))
        {
            ExecuteGCode("G0 X110 Y110 Z0");
            return;
        }

        float x = -1;
        float y = -1;
        float z = -1;

        string[] parts = line.Split(' ');

        foreach (string p in parts)
        {
            if (p.StartsWith("X"))
                x = float.Parse(p.Substring(1));

            if (p.StartsWith("Y"))
                y = float.Parse(p.Substring(1));

            if (p.StartsWith("Z"))
                z = float.Parse(p.Substring(1));
        }

        // Z G-code -> Y Unity (Puente)
        if (z >= 0)
        {
            float unityY = Mathf.Lerp(0f, 0.23f, z / 250f);

            Vector3 pos = puente.position;
            pos.y = unityY;
            puente.position = pos;
        }

        // Y G-code -> Z Unity (Cama)
        if (y >= 0)
        {
            float unityZ = Mathf.Lerp(-0.10f, 0.10f, y / 220f);

            Vector3 pos = cama.position;
            pos.z = unityZ;
            cama.position = pos;
        }

        // X G-code -> X Unity (Extrusor invertido)
        if (x >= 0)
        {
            float unityX = Mathf.Lerp(0.10f, -0.10f, x / 220f);

            Vector3 pos = extrusor.position;
            pos.x = unityX;
            extrusor.position = pos;
        }
    }
}