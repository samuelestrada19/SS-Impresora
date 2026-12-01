using UnityEngine;
using UnityEngine.SceneManagement; // Librería necesaria para controlar las escenas

public class ReiniciarSimulacion : MonoBehaviour
{
    public void Boton_ReiniciarTodo()
    {
        // Obtiene el nombre de la escena actual en la que estás (SampleScene) y la recarga
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}