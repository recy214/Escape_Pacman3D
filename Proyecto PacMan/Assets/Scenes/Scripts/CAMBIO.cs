using UnityEngine;
using UnityEngine.SceneManagement; // ¡Importante! Agregar esta línea

public class CAMBIO : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {
        // Ejemplo: Cambiar de escena al presionar la tecla Espacio
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene("PacMan3D");
        }
    }
}